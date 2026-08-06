namespace Web.Shared.Services.Auth {

    public interface IAuthService {
        Task<(bool Success, string? Error)> LoginAsync(string email, string password);
        Task LogoutAsync();
        Task<bool> TryRefreshTokenAsync();

        Task<(bool Success, string? Message)> ForgotPasswordAsync(string email);
        Task<(bool Success, string? Message)> ResetPassword(string email, string code, string newPassword);
    }
}
