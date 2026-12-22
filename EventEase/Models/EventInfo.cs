namespace EventEase.Models;

public sealed class EventInfo(int id, string name, DateOnly date, string location, string description)
{
    public int Id { get; } = id;
    public string Name { get; set; } = name;
    public DateOnly Date { get; set; } = date;
    public string Location { get; set; } = location;
    public string Description { get; } = description;
}
