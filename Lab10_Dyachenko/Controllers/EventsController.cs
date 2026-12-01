using Lab10_Dyachenko.Application;
using Lab10_Dyachenko.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Lab10_Dyachenko.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly EventService _eventService;

    public EventsController(EventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _eventService.GetEventsAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _eventService.GetEventByIdAsync(id);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Event eventItem)
    {
        var ok = await _eventService.AddEventAsync(eventItem);
        if (!ok) return BadRequest("Некорректные данные события.");
        return CreatedAtAction(nameof(Get), new { id = eventItem.Id }, eventItem);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] Event eventItem)
    {
        if (id != eventItem.Id) return BadRequest();
        await _eventService.UpdateEventAsync(eventItem);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _eventService.DeleteEventAsync(id);
        return NoContent();
    }
}