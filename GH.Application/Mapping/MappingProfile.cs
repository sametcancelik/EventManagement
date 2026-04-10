using AutoMapper;
using GH.Application.DTOs.Events;
using GH.Application.DTOs.Participants;
using GH.Domain.Entities;
using System.Linq;

namespace GH.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Event, EventSummaryDto>();
        CreateMap<Event, EventDetailsDto>()
            .ForMember(d => d.Attendees, opt =>
            {
                opt.MapFrom(s => s.Attendees);
                opt.NullSubstitute(new List<EventAttendeeDto>());
            })
            .AfterMap((src, dest) =>
            {
                dest.Attendees = (dest.Attendees ?? new List<EventAttendeeDto>())
                    .OrderBy(a => a.FirstName)
                    .ThenBy(a => a.LastName)
                    .ToList();
            });
        CreateMap<EventParticipant, EventAttendeeDto>()
            .ForMember(d => d.ParticipantId, opt => opt.MapFrom(s => s.ParticipantId))
            .ForMember(d => d.FirstName, opt => opt.MapFrom(s => s.Participant != null ? s.Participant.FirstName : string.Empty))
            .ForMember(d => d.LastName, opt => opt.MapFrom(s => s.Participant != null ? s.Participant.LastName : string.Empty))
            .ForMember(d => d.Email, opt => opt.MapFrom(s => s.Participant != null ? s.Participant.Email : string.Empty))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status));

        CreateMap<Participant, ParticipantDto>()
            .ForMember(d => d.FirstName, opt => opt.NullSubstitute(string.Empty))
            .ForMember(d => d.LastName, opt => opt.NullSubstitute(string.Empty))
            .ForMember(d => d.Email, opt => opt.NullSubstitute(string.Empty));
    }
}
