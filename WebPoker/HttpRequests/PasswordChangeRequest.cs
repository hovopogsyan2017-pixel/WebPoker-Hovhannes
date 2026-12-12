namespace WebPoker.HttpRequests;
public record PasswordChangeRequest(string CurrentPassword, string NewPassword);