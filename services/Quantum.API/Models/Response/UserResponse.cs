namespace Quantum.API.Models.Request
{
    public class UserResponse
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string? PasswordSalt { get; set; } 

        public string Role { get; set; } 

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

    }
}
