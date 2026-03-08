using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private readonly List<Event> _events = new()
        {
            new Event { Id = 1, Name = "Tech Conference", Date = DateTime.Now.AddDays(10), Location = "Mumbai" },
            new Event { Id = 2, Name = "Corporate Meetup", Date = DateTime.Now.AddDays(20), Location = "Delhi" }
        };

        public List<Event> GetEvents() => _events;

        public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);
    }
}