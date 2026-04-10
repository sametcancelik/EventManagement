using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using GH.Application.Mapping;
using GH.Application.Interfaces;
using GH.Application.Services;

namespace GH.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IParticipantService, ParticipantService>();
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        return services;
    }
}
