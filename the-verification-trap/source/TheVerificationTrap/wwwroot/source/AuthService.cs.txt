using TheVerificationTrap.Data;
using TheVerificationTrap.DTOs;
using TheVerificationTrap.Models;

namespace TheVerificationTrap.Services;

public class AuthService
{
    private readonly LabDataStore store;

    public AuthService(LabDataStore store) => this.store = store;

    public (User? user, string? error) Register(RegisterRequest request)
    {
        lock (store.Gate)
        {
            if (store.Users.Any(u => u.Email.Equals(request.Email.Trim(), StringComparison.OrdinalIgnoreCase)))
                return (null, "Email is already registered.");
            if (store.Users.Any(u => u.Username.Equals(request.Username.Trim(), StringComparison.OrdinalIgnoreCase)))
                return (null, "Username is already taken.");

            var user = new User
            {
                Id = store.NextUserId(),
                Username = request.Username.Trim(),
                Email = request.Email.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };
            store.Users.Add(user);
            store.GetProgress(user.Id);

            store.Tokens.Add(new EmailVerificationToken
            {
                Id = store.NextTokenId(),
                UserId = user.Id,
                Email = user.Email,
                Token = Guid.NewGuid().ToString("N"),
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            });

            return (user, null);
        }
    }

    public (User? user, string? error) Login(LoginRequest request)
    {
        var email = request.Email.Trim();
        User? user;
        lock (store.Gate)
            user = store.Users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return (null, "Invalid email or password.");

        return (user, null);
    }
}
