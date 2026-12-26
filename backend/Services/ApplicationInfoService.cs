using PaymentSystem.Models;
namespace PaymentSystem.Services;

public sealed class ApplicationInfoService(IHostEnvironment environment) : IApplicationInfoService
{
    public ApplicationInfo GetInfo() => new("Payment System", environment.EnvironmentName, "1.0.0");
}
