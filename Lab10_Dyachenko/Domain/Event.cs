namespace Lab10_Dyachenko.Domain;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Organizer { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public decimal TicketPrice { get; set; }
    public int AvailableTickets { get; set; }
}