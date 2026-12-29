namespace TaskManagement.Models
{
    public class User
    {
        public long Id { get; set; }

        public string Username { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string HashedPassword { get; set; } = null!;
    }
}