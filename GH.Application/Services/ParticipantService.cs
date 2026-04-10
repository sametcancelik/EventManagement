using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using GH.Domain.Repositories;
using GH.Domain.Entities;
using AutoMapper;
using GH.Application.DTOs.Participants;
using GH.Application.Interfaces;
using GH.Application.DTOs.Common;

namespace GH.Application.Services;

public class ParticipantService : IParticipantService
{
    private readonly IGenericRepository<Participant> _participants;
    private readonly IUnitOfWork _uow;
    private readonly IValidator<ParticipantCreateRequest> _validator;
    private readonly IMapper _mapper;

    public ParticipantService(IGenericRepository<Participant> participants, IUnitOfWork uow, IValidator<ParticipantCreateRequest> validator, IMapper mapper)
    {
        _participants = participants;
        _uow = uow;
        _validator = validator;
        _mapper = mapper;
    }

    public async Task<ServiceResponse<ParticipantDto?>> GetByIdAsync(Guid id)
    {
        var entity = await _participants.GetByIdAsync(id);
        return new ServiceResponse<ParticipantDto?> { IsSuccess = true, Data = entity == null ? null : _mapper.Map<ParticipantDto>(entity) };
    }
    public async Task<ServiceResponse<List<ParticipantDto>>> GetAllAsync()
    {
        var list = await _participants.GetAllAsync();
        return new ServiceResponse<List<ParticipantDto>> { IsSuccess = true, Data = _mapper.Map<List<ParticipantDto>>(list) };
    }

    public async Task<ServiceResponse<ParticipantDto?>> CreateAsync(ParticipantCreateRequest dto)
    {
        var errors = new List<string>();
        var result = await _validator.ValidateAsync(dto);
        if (!result.IsValid)
        {
            errors.AddRange(result.Errors.Select(e => e.ErrorMessage));
            return new ServiceResponse<ParticipantDto?> { IsSuccess = false, Errors = errors };
        }
        var existing = (await _participants.GetAllAsync()).Any(p => p.Email.ToLower() == dto.Email.Trim().ToLower());
        if (existing)
        {
            errors.Add("E-posta sistemde mevcut.");
            return new ServiceResponse<ParticipantDto?> { IsSuccess = false, Errors = errors };
        }
        var p = new Participant
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim()
        };
        await _participants.AddAsync(p);
        await _uow.SaveChangesAsync();
        var mapped = _mapper.Map<ParticipantDto>(p);
        return new ServiceResponse<ParticipantDto?> { IsSuccess = true, Data = mapped };
    }
}
