using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GH.Application.DTOs.Events;
using GH.Application.DTOs.Common;

namespace GH.Application.Interfaces;

public interface IEventService
{
    Task<ServiceResponse<List<EventSummaryDto>>> GetAllAsync();
    Task<ServiceResponse<EventDetailsDto?>> GetDetailsAsync(Guid id);
    Task<ServiceResponse<EventDetailsDto?>> CreateAsync(EventCreateRequest dto);
    Task<ServiceResponse<EventDetailsDto?>> AddAttendeeAsync(Guid eventId, Guid participantId);
    Task<ServiceResponse<EventDetailsDto?>> RemoveAttendeeAsync(Guid eventId, Guid participantId);
}
