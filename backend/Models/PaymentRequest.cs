namespace PaymentSystem.Models;

public sealed class PaymentRequest
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    public string Status { get; set; } = "New";
    public int CounterpartyId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
public sealed record Counterparty(int Id, string Name);
public sealed record AppUser(int Id, string Name, string Login, string Role)
{
    public string? PasswordHash { get; set; }
}
