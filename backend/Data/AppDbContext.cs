using Microsoft.EntityFrameworkCore;
using PaymentSystem.Models;
namespace PaymentSystem.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PaymentRequest> PaymentRequests => Set<PaymentRequest>();
    public DbSet<Counterparty> Counterparties => Set<Counterparty>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var c = model.Entity<Counterparty>();
        c.ToTable("counterparties");
        c.HasKey(x => x.Id);
        c.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue: 5);
        c.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        c.HasData(new Counterparty(2,"ООО Связь"), new Counterparty(3,"ООО Пример"), new Counterparty(4,"ООО Поставщик"));
        var u = model.Entity<AppUser>();
        u.ToTable("users", t => t.HasCheckConstraint("users_role_check", "role IN ('Manager','DepartmentHead','Director')"));
        u.HasKey(x => x.Id);
        u.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue: 7);
        u.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        u.Property(x => x.Login).HasColumnName("login").HasMaxLength(100).IsRequired();
        u.Property(x => x.Role).HasColumnName("role").HasMaxLength(30).IsRequired();
        u.HasIndex(x => x.Login).IsUnique();
        u.Property(x => x.PasswordHash).HasColumnName("password_hash");
        u.HasData(new AppUser(2,"Менеджер","manager","Manager"), new AppUser(3,"Руководитель отдела","head","DepartmentHead"), new AppUser(5,"Директор","director","Director"), new AppUser(6,"Другой директор","director2","Director"));
        var p = model.Entity<PaymentRequest>();
        p.ToTable("payment_requests", t => {
            t.HasCheckConstraint("payment_requests_title_check", "char_length(btrim(title)) BETWEEN 5 AND 80");
            t.HasCheckConstraint("payment_requests_description_check", "char_length(btrim(description)) BETWEEN 10 AND 500");
            t.HasCheckConstraint("payment_requests_amount_check", "amount > 0");
            t.HasCheckConstraint("payment_requests_status_check", "status IN ('New','InProgress','Closed','Cancelled')");
        });
        p.HasKey(x => x.Id);
        p.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        p.Property(x => x.Number).HasColumnName("number");
        p.HasIndex(x => x.Number).IsUnique();
        p.Property(x => x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
        p.Property(x => x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
        p.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12,2);
        p.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("New").IsRequired();
        p.Property(x => x.CounterpartyId).HasColumnName("counterparty_id");
        p.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
        p.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");
        p.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz").HasDefaultValueSql("now()");
        p.HasOne<Counterparty>().WithMany().HasForeignKey(x => x.CounterpartyId).OnDelete(DeleteBehavior.NoAction);
        p.HasOne<AppUser>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.NoAction);
        p.HasOne<AppUser>().WithMany().HasForeignKey(x => x.AssigneeUserId).OnDelete(DeleteBehavior.NoAction);
        p.HasIndex(x => x.Status).HasDatabaseName("payment_requests_status_idx");
        p.HasIndex(x => x.CounterpartyId).HasDatabaseName("payment_requests_counterparty_id_idx");
    }
}
