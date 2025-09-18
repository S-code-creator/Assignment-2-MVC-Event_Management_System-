using Assignment___2__MVC___Project_.Models.Enum;

namespace Assignment___2__MVC___Project_.Models
{
    public class UserViewModel
    {
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName => $"{FirstName} {LastName}";
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public UserType UserType { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
