using System;
using System.Collections.Generic;

namespace GH.Application.DTOs.Events;

public class EventCreateRequest
{
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public List<Guid> SelectedParticipantIds { get; set; } = new();
}

