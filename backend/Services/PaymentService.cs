using Microsoft.EntityFrameworkCore;
using Npgsql;
using PaymentSystem.Data;
using PaymentSystem.Models;
namespace PaymentSystem.Services;

public sealed class PaymentException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}

public sealed class PaymentService(AppDbContext db)
{
    private bool HasRole(int user, string role) => db.Users.Any(x => x.Id == user && x.Role == role);
    public object[] Directors() => db.Users.AsNoTracking().Where(x => x.Role == "Director").OrderBy(x => x.Id).Select(x => new { x.Id, x.Name }).ToArray();
    public Counterparty[] Counterparties() => db.Counterparties.AsNoTracking().OrderBy(x => x.Id).ToArray();
    private IQueryable<PaymentRequest> Visible(int user)
    {
        var query = db.PaymentRequests.AsNoTracking();
        if (HasRole(user, "DepartmentHead")) return query;
        if (HasRole(user, "Manager")) return query.Where(x => x.CreatedByUserId == user);
        if (HasRole(user, "Director")) return query.Where(x => x.AssigneeUserId == user);
        throw new PaymentException(403, "Нет доступа");
    }
    public PaymentRequest[] List(int user) => Visible(user).OrderBy(x => x.Id).ToArray();
    private PaymentRequest Find(int id) => db.PaymentRequests.Find(id) ?? throw new PaymentException(404, "Заявка не найдена");
    public PaymentRequest Get(int id, int user)
    {
        var item = Find(id);
        if (!Visible(user).Any(x => x.Id == id)) throw new PaymentException(403, "Нет доступа к заявке");
        return item;
    }
    // Serialize writes so simultaneous requests cannot allocate the same number or race a status transition.
    private PaymentRequest Write(Func<PaymentRequest> operation)
    {
        using var tx = db.Database.BeginTransaction();
        db.Database.ExecuteSqlRaw("LOCK TABLE payment_requests IN SHARE ROW EXCLUSIVE MODE");
        try
        {
            var item = operation();
            db.SaveChanges();
            tx.Commit();
            return item;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
        {
            throw new PaymentException(409, "Номер заявки уже существует");
        }
    }
    public PaymentRequest Create(CreatePaymentDto body, int user) => Write(() =>
    {
        if (!HasRole(user, "Manager")) throw new PaymentException(403, "Создавать заявки может менеджер");
        if (!db.Counterparties.Any(x => x.Id == body.CounterpartyId)) throw new PaymentException(404, "Контрагент не найден");
        int number = checked((db.PaymentRequests.Max(x => (int?)x.Number) ?? 1000) + 1);
        var item = new PaymentRequest { Number = number, Title = body.Title.Trim(), Description = body.Description.Trim(), Amount = body.Amount, Status = "New", CounterpartyId = body.CounterpartyId, CreatedByUserId = user, CreatedAt = DateTimeOffset.UtcNow };
        db.PaymentRequests.Add(item);
        return item;
    });
    public PaymentRequest Assign(int id, int assignee, int user) => Write(() =>
    {
        var item = Find(id);
        if (!db.Users.Any(x => x.Id == assignee)) throw new PaymentException(404, "Исполнитель не найден");
        if (!HasRole(user, "DepartmentHead")) throw new PaymentException(403, "Нет права назначения");
        if (item.Status != "New" || !HasRole(assignee, "Director"))
            throw new PaymentException(409, "Назначение исполнителя запрещено");
        item.AssigneeUserId = assignee;
        return item;
    });
    public PaymentRequest ChangeStatus(int id, string status, int user) => Write(() =>
    {
        var item = Find(id);
        bool director = HasRole(user, "Director");
        bool head = HasRole(user, "DepartmentHead");
        if (director && item.AssigneeUserId != user) throw new PaymentException(403, "Заявка назначена другому исполнителю или не назначена");
        if (!director && !(head && status == "Cancelled")) throw new PaymentException(403, "Нет права изменения статуса");
        bool assignedDirector = item.AssigneeUserId == user && director;
        bool allowed = (item.Status, status) switch
        {
            ("New", "InProgress") => assignedDirector,
            ("InProgress", "Closed") => assignedDirector,
            ("New", "Cancelled") => HasRole(user, "DepartmentHead"),
            ("InProgress", "Cancelled") => assignedDirector,
            _ => false
        };
        if (!allowed) throw new PaymentException(409, "Переход статуса запрещён");
        item.Status = status;
        return item;
    });
}
