using System.Collections.Concurrent;
using AwarexOtpLab.Models;
using Microsoft.AspNetCore.Identity;

namespace AwarexOtpLab.LabStorage;

public class LabData
{
    public List<Student> Students { get; } = new();

    public ConcurrentDictionary<string, LoginSession>
        Sessions
    { get; } = new();

    public ConcurrentDictionary<string, OtpRecord>
        OtpRecords
    { get; } = new();

    public LabData()
    {
        var student = new Student
        {
            Id = 101,
            FullName = "Omar",
            Username = "omar",
            Email = "omar@university.test",
            TwoFactorEnabled = true
        };

        var hasher = new PasswordHasher<Student>();

        student.PasswordHash =
            hasher.HashPassword(student, "Omar@1234");

        Students.Add(student);

        var player = new Student
        {
            Id = 102,
            FullName = "Player",
            Username = "player",
            Email = "player@university.test",
            TwoFactorEnabled = true
        };

        player.PasswordHash =
            hasher.HashPassword(player, "Player@1234");

        Students.Add(player);
    }
}