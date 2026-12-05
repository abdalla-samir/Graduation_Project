namespace AWAREX_XSS_Lab.Data;

public class LabUser
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
}

public class LabData
{
    public List<LabUser> Users { get; } = new()
    {
        new LabUser
        {
            Id = 1,
            Username = "player",
            Password = "Player@1234",
            Name = "Player",
            Role = "Student"
        },
        new LabUser
        {
            Id = 2,
            Username = "omar",
            Password = "Omar@1234",
            Name = "Omar",
            Role = "Student"
        }
    };
}
