using System;
using GH.Domain.Repositories;
using GH.Application.Interfaces;
using GH.Application.Services;
using GH.Infrastructure.Data;
using GH.Infrastructure.Repositories;
using GH.Infrastructure.GoRest;
using GH.Infrastructure.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GH.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db");
        });

        services.AddScoped<DbContext, AppDbContext>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IEventQueries, EventQueries>();

        services.Configure<GoRestOptions>(configuration.GetSection("GoRest"));
        services.AddHttpClient("GoRest", (sp, client) =>
        {
            var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<GoRestOptions>>().Value;
            client.BaseAddress = new Uri(string.IsNullOrWhiteSpace(opts.BaseUrl) ? "https://gorest.co.in/public/v2/" : opts.BaseUrl);
            if (!string.IsNullOrWhiteSpace(opts.ApiToken))
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", opts.ApiToken);
        });
        services.AddScoped<IGoRestUserService, GoRestUserService>();
        return services;
    }
}
