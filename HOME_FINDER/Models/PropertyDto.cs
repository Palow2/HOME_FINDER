public class PropertyDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Location { get; set; }
    public decimal Price { get; set; }
    public string ImageUrl { get; set; }
    public string AgentName { get; set; } // flattening navigation
}
