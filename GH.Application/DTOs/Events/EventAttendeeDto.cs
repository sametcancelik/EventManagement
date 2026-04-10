using System;
using GH.Domain.Entities;

namespace GH.Application.DTOs.Events;

public class EventAttendeeDto
{
    public Guid ParticipantId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public ParticipationStatus Status { get; set; }
}

