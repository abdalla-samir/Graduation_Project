using System.Security.Cryptography;

namespace AwarexOtpLab.Services;

public class OtpService
{
    public string GenerateOtp()
    {
        return RandomNumberGenerator
            .GetInt32(0, 10000)
            .ToString("D4");
    }

    public DateTime GetExpiration()
    {
        return DateTime.UtcNow.AddMinutes(5);
    }
}