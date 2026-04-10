using System;
using System.Collections.Generic;

namespace GH.Application.DTOs.Events;

public class EventDetailsDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public List<EventAttendeeDto> Attendees { get; set; } = new();
}

