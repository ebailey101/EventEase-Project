namespace EventEase.Models;

internal static class EventCatalog
{
    public static IReadOnlyList<EventInfo> Events { get; } = Array.AsReadOnly(new EventInfo[]
    {
        new(1, "Corporate Leadership Summit", new DateOnly(2027, 3, 12), "Chicago, IL",
            "A day of leadership talks and workshops for teams and business leaders."),
        new(2, "Spring Networking Reception", new DateOnly(2027, 4, 16), "Seattle, WA",
            "Meet local professionals over refreshments and guided introductions."),
        new(3, "Community Celebration", new DateOnly(2027, 5, 8), "Austin, TX",
            "An afternoon of live music, food, and activities for the whole community.")
    });

    public static EventInfo? Find(int id) => Events.FirstOrDefault(item => item.Id == id);
}
