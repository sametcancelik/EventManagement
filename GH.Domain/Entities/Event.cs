using System;
using System.Collections.Generic;

namespace GH.Domain.Entities;

public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public ICollection<EventParticipant> Attendees { get; set; } = new List<EventParticipant>();
}

