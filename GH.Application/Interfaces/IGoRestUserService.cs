using System.Collections.Generic;
using System.Threading.Tasks;
using GH.Application.DTOs.GoRest;
using GH.Application.DTOs.Common;

namespace GH.Application.Interfaces;

public interface IGoRestUserService
{
    Task<ServiceResponse<List<GoRestUserDto>>> GetUsersAsync(int page = 1);
    Task<ServiceResponse<GoRestUserDto?>> GetUserAsync(int id);
    Task<ServiceResponse<GoRestUserDto>> CreateUserAsync(GoRestCreateUserRequest dto);
    Task<ServiceResponse<GoRestUserDto>> UpdateUserAsync(int id, GoRestUpdateUserRequest dto);
    Task<ServiceResponse<bool>> DeleteUserAsync(int id);
}
