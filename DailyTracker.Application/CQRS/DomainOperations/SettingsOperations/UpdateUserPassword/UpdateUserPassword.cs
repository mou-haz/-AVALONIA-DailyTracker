namespace DailyTracker.Application.DomainOperations;

internal sealed record UpdateUserPassword(string NewPassword,string SerialNumber) : CommandBase;