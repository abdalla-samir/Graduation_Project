namespace AwarexOtpLab.Models;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Email { get; set; } = "";
    public bool TwoFactorEnabled { get; set; } = true;
}