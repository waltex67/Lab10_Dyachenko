namespace Lab10_Dyachenko.Domain;

public interface IEventRepository
{
    Task<IEnumerable<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(int id);
    Task AddAsync(Event eventItem);
    Task UpdateAsync(Event eventItem);
    Task DeleteAsync(int id);
}