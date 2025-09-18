namespace Assignment___2__MVC___Project_.Models
{
    public class EventViewModel
    {
        public int EventId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; }
        public string? Address { get; set; }
        public UserViewModel? assignedUser { get; set; }
        public string? Category { get; set; }
    }
}
