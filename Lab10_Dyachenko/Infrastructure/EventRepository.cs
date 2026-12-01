using Lab10_Dyachenko.Domain;

namespace Lab10_Dyachenko.Infrastructure;

public class EventRepository : IEventRepository
{
    private readonly List<Event> _events = new()
    {
        new Event
        {
            Id = 1,
            Title = "Tech & Code Conference",
            Organizer = "Kharkiv IT Community",
            EventDate = new DateTime(2026, 12, 20),
            TicketPrice = 500m,
            AvailableTickets = 120
        },
        new Event
        {
            Id = 2,
            Title = "Indie Music Night",
            Organizer = "Stage Events",
            EventDate = new DateTime(2026, 12, 27),
            TicketPrice = 350m,
            AvailableTickets = 80
        }
    };

    public Task<IEnumerable<Event>> GetAllAsync() =>
        Task.FromResult<IEnumerable<Event>>(_events);

    public Task<Event?> GetByIdAsync(int id) =>
        Task.FromResult(_events.FirstOrDefault(e => e.Id == id));

    public Task AddAsync(Event eventItem)
    {
        eventItem.Id = _events.Count == 0 ? 1 : _events.Max(e => e.Id) + 1;
        _events.Add(eventItem);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Event eventItem)
    {
        var index = _events.FindIndex(e => e.Id == eventItem.Id);
        if (index != -1)
            _events[index] = eventItem;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var item = _events.FirstOrDefault(e => e.Id == id);
        if (item != null)
            _events.Remove(item);
        return Task.CompletedTask;
    }
}