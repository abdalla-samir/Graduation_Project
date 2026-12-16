namespace AwarexOtpLab.Services;

public class OtpSecuritySimulation
{
    public object Compare()
    {
        const int totalPossibilities = 10000;
        const int protectedAttempts = 5;

        return new
        {
            labId = 5,
            labName = "2FA OTP Brute Force",
            simulation = true,
            otpDigits = 4,
            expirationMinutes = 5,
            totalPossibilities,

            withoutProtection = new
            {
                attemptLimit = "Unlimited"
            },

            withProtection = new
            {
                attemptLimit = protectedAttempts,
                successProbabilityPercent = 0.05
            },

            completed = true
        };
    }
}