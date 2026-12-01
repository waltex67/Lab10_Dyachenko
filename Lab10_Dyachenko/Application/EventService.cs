using Lab10_Dyachenko.Domain;

namespace Lab10_Dyachenko.Application;

public class EventService
{
    private readonly IEventRepository _eventRepository;

    public EventService(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public Task<IEnumerable<Event>> GetEventsAsync() =>
        _eventRepository.GetAllAsync();

    public Task<Event?> GetEventByIdAsync(int id) =>
        _eventRepository.GetByIdAsync(id);

    public async Task<bool> AddEventAsync(Event eventItem)
    {
        if (string.IsNullOrWhiteSpace(eventItem.Title) || eventItem.TicketPrice < 0 || eventItem.AvailableTickets < 0)
            return false;

        await _eventRepository.AddAsync(eventItem);
        return true;
    }

    public Task UpdateEventAsync(Event eventItem) =>
        _eventRepository.UpdateAsync(eventItem);

    public Task DeleteEventAsync(int id) =>
        _eventRepository.DeleteAsync(id);
}