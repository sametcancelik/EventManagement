using System.Collections.Generic;
using System.Threading.Tasks;
using GH.Application.DTOs.Participants;
using GH.Application.DTOs.Common;

namespace GH.Application.Interfaces;

public interface IParticipantService
{
    Task<ServiceResponse<ParticipantDto?>> GetByIdAsync(Guid id);
    Task<ServiceResponse<List<ParticipantDto>>> GetAllAsync();
    Task<ServiceResponse<ParticipantDto?>> CreateAsync(ParticipantCreateRequest dto);
}
