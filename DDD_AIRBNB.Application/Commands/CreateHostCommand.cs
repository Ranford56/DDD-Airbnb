namespace DDD_AIRBNB.Application.HostServices
{
    
    public record CreateHostCommand(
        string Name,
        string Email,
        string? PhoneNumber
    );
}
