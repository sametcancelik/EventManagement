using System.Net.Http.Json;
using GH.Application.Interfaces;
using GH.Application.DTOs.GoRest;
using GH.Application.DTOs.Common;
using Microsoft.Extensions.Options;

namespace GH.Infrastructure.GoRest;

public class GoRestUserService : IGoRestUserService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly GoRestOptions _options;

    public GoRestUserService(IHttpClientFactory httpClientFactory, IOptions<GoRestOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public async Task<ServiceResponse<List<GoRestUserDto>>> GetUsersAsync(int page = 1)
    {
        var client = CreateClient();
        var response = await client.GetAsync($"users?page={page}");
        if (!response.IsSuccessStatusCode)
            return new ServiceResponse<List<GoRestUserDto>> { IsSuccess = false, Errors = new List<string> { "Kullanıcı listesi alınamadı." } };
        var users = await response.Content.ReadFromJsonAsync<List<GoRestUserDto>>() ?? new List<GoRestUserDto>();
        return new ServiceResponse<List<GoRestUserDto>> { IsSuccess = true, Data = users };
    }

    public async Task<ServiceResponse<GoRestUserDto?>> GetUserAsync(int id)
    {
        var client = CreateClient();
        var response = await client.GetAsync($"users/{id}");
        if (!response.IsSuccessStatusCode) return new ServiceResponse<GoRestUserDto?> { IsSuccess = false, Errors = new List<string> { "Kullanıcı getirilemedi." } };
        var dto = await response.Content.ReadFromJsonAsync<GoRestUserDto>();
        return new ServiceResponse<GoRestUserDto?> { IsSuccess = true, Data = dto };
    }

    public async Task<ServiceResponse<GoRestUserDto>> CreateUserAsync(GoRestCreateUserRequest dto)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("users", dto);
        if (!response.IsSuccessStatusCode) return new ServiceResponse<GoRestUserDto> { IsSuccess = false, Errors = new List<string> { "Kullanıcı oluşturulamadı." } };
        var created = await response.Content.ReadFromJsonAsync<GoRestUserDto>() ?? new GoRestUserDto();
        return new ServiceResponse<GoRestUserDto> { IsSuccess = true, Data = created, Message = "Kullanıcı oluşturuldu." };
    }

    public async Task<ServiceResponse<GoRestUserDto>> UpdateUserAsync(int id, GoRestUpdateUserRequest dto)
    {
        var client = CreateClient();
        var response = await client.PutAsJsonAsync($"users/{id}", dto);
        if (!response.IsSuccessStatusCode) return new ServiceResponse<GoRestUserDto> { IsSuccess = false, Errors = new List<string> { "Kullanıcı güncellenemedi." } };
        var updated = await response.Content.ReadFromJsonAsync<GoRestUserDto>() ?? new GoRestUserDto();
        return new ServiceResponse<GoRestUserDto> { IsSuccess = true, Data = updated, Message = "Kullanıcı güncellendi." };
    }

    public async Task<ServiceResponse<bool>> DeleteUserAsync(int id)
    {
        var client = CreateClient();
        var response = await client.DeleteAsync($"users/{id}");
        if (!response.IsSuccessStatusCode) return new ServiceResponse<bool> { IsSuccess = false, Errors = new List<string> { "Kullanıcı silinemedi." } };
        return new ServiceResponse<bool> { IsSuccess = true, Data = true, Message = "Kullanıcı silindi." };
    }

    private HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient("GoRest");
        if (!string.IsNullOrWhiteSpace(_options.ApiToken) && client.DefaultRequestHeaders.Authorization == null)
        {
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.ApiToken);
        }
        return client;
    }
}
