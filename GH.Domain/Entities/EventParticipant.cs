using System;

namespace GH.Domain.Entities;

public class EventParticipant
{
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;
    public Guid ParticipantId { get; set; }
    public virtual Participant Participant { get; set; } = null!;
    public ParticipationStatus Status { get; set; } = ParticipationStatus.Pending;
}

