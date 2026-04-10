using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using GH.Domain.Repositories;
using GH.Domain.Entities;
using AutoMapper;
using GH.Application.DTOs.Events;
using GH.Application.Interfaces;
using GH.Application.DTOs.Common;

namespace GH.Application.Services;

public class EventService : IEventService
{
    private readonly IGenericRepository<Event> _events;
    private readonly IParticipantService _participants;
    private readonly IEventQueries _queries;
    private readonly IUnitOfWork _uow;
    private readonly IValidator<EventCreateRequest> _validator;
    private readonly IMapper _mapper;

    public EventService(
        IGenericRepository<Event> events,
        IParticipantService participants,
        IEventQueries queries,
        IUnitOfWork uow,
        IValidator<EventCreateRequest> validator,
        IMapper mapper)
    {
        _events = events;
        _participants = participants;
        _queries = queries;
        _uow = uow;
        _validator = validator;
        _mapper = mapper;
    }

    public async Task<ServiceResponse<List<EventSummaryDto>>> GetAllAsync()
    {
        var list = await _events.GetAllAsync();
        return new ServiceResponse<List<EventSummaryDto>> { IsSuccess = true, Data = _mapper.Map<List<EventSummaryDto>>(list) };
    }

    public async Task<ServiceResponse<EventDetailsDto?>> GetDetailsAsync(Guid id)
    {
        var entity = await _queries.GetEventWithAttendeesAsync(id);
        return new ServiceResponse<EventDetailsDto?> { IsSuccess = true, Data = entity == null ? null : _mapper.Map<EventDetailsDto>(entity) };
    }

    public async Task<ServiceResponse<EventDetailsDto?>> CreateAsync(EventCreateRequest dto)
    {
        var result = await _validator.ValidateAsync(dto);
        var errors = new List<string>();
        if (!result.IsValid)
        {
            errors.AddRange(result.Errors.Select(e => e.ErrorMessage));
            return new ServiceResponse<EventDetailsDto?> { IsSuccess = false, Errors = errors };
        }
        if (dto.Date == default)
        {
            errors.Add("Tarih zorunludur.");
            return new ServiceResponse<EventDetailsDto?> { IsSuccess = false, Errors = errors };
        }
        var e = new Event
        {
            Title = dto.Title.Trim(),
            Date = dto.Date,
            Location = dto.Location.Trim(),
            Details = dto.Details?.Trim() ?? ""
        };
        await _events.AddAsync(e);
        if (dto.SelectedParticipantIds.Any())
        {
            foreach (var pid in dto.SelectedParticipantIds.Distinct())
            {
                e.Attendees.Add(new EventParticipant { EventId = e.Id, ParticipantId = pid, Status = ParticipationStatus.Attending });
            }
        }
        await _uow.SaveChangesAsync();
        var mapped = _mapper.Map<EventDetailsDto>(e);
        return new ServiceResponse<EventDetailsDto?> { IsSuccess = true, Data = mapped };
    }

    public async Task<ServiceResponse<EventDetailsDto?>> AddAttendeeAsync(Guid eventId, Guid participantId)
    {
        var e = await _queries.GetEventWithAttendeesAsync(eventId);
        if (e == null) return new ServiceResponse<EventDetailsDto?> { IsSuccess = false, Errors = new List<string> { "Etkinlik bulunamadı." } };
        if (e.Attendees.Any(a => a.ParticipantId == participantId))
        {
            return new ServiceResponse<EventDetailsDto?> { IsSuccess = true, Data = _mapper.Map<EventDetailsDto>(e) };
        }
        var participant = await _participants.GetByIdAsync(participantId);
        if (participant == null) return new ServiceResponse<EventDetailsDto?> { IsSuccess = false, Errors = new List<string> { "Katılımcı bulunamadı." } };

        e.Attendees.Add(new EventParticipant { EventId = e.Id, ParticipantId = participantId, Status = ParticipationStatus.Attending });
        await _uow.SaveChangesAsync();
        var reloaded = await _queries.GetEventWithAttendeesAsync(eventId);
        return new ServiceResponse<EventDetailsDto?> { IsSuccess = true, Data = reloaded == null ? null : _mapper.Map<EventDetailsDto>(reloaded) };
    }

    public async Task<ServiceResponse<EventDetailsDto?>> RemoveAttendeeAsync(Guid eventId, Guid participantId)
    {
        var e = await _queries.GetEventWithAttendeesAsync(eventId);
        if (e == null) return new ServiceResponse<EventDetailsDto?> { IsSuccess = false, Errors = new List<string> { "Etkinlik bulunamadı." } };
        var link = e.Attendees.FirstOrDefault(a => a.ParticipantId == participantId);
        if (link == null) return new ServiceResponse<EventDetailsDto?> { IsSuccess = true, Data = _mapper.Map<EventDetailsDto>(e) };
        e.Attendees.Remove(link);
        await _uow.SaveChangesAsync();
        var reloaded = await _queries.GetEventWithAttendeesAsync(eventId);
        return new ServiceResponse<EventDetailsDto?> { IsSuccess = true, Data = reloaded == null ? null : _mapper.Map<EventDetailsDto>(reloaded) };
    }
}
