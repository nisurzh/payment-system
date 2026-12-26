using System.ComponentModel.DataAnnotations;
namespace PaymentSystem.Models;

public sealed class CreatePaymentDto : IValidatableObject
{
    [Required] public string Title { get; set; } = "";
    [Required] public string Description { get; set; } = "";
    [Range(1, int.MaxValue)] public int CounterpartyId { get; set; }
    public decimal Amount { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if ((Title?.Trim().Length ?? 0) is < 5 or > 80)
            yield return new ValidationResult("Тема: от 5 до 80 символов", new[] { nameof(Title) });
        if ((Description?.Trim().Length ?? 0) is < 10 or > 500)
            yield return new ValidationResult("Описание: от 10 до 500 символов", new[] { nameof(Description) });
        if (Amount <= 0 || Amount > 9999999999.99m || decimal.Round(Amount, 2) != Amount)
            yield return new ValidationResult("Некорректная сумма оплаты", new[] { nameof(Amount) });
    }
}
public sealed class AssignPaymentDto
{
    [Range(1, int.MaxValue)] public int AssigneeUserId { get; set; }
}
public sealed class ChangeStatusDto
{
    [Required] [RegularExpression("^(New|InProgress|Closed|Cancelled)$")]
    public string Status { get; set; } = "";
}
