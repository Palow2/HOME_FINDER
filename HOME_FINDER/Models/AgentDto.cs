namespace HOME_FINDER.DTOs
{
    public class AgentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } // FirstName + LastName
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
