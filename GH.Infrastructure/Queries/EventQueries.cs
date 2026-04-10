using System;
using System.Threading.Tasks;
using GH.Application.Interfaces;
using GH.Domain.Entities;
using GH.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GH.Infrastructure.Queries;

public class EventQueries : IEventQueries
{
    private readonly AppDbContext _context;

    public EventQueries(AppDbContext context)
    {
        _context = context;
    }

    public Task<Event?> GetEventWithAttendeesAsync(Guid id)
    {
        return _context.Events
            .Include(e => e.Attendees)
                .ThenInclude(a => a.Participant)
            .FirstOrDefaultAsync(e => e.Id == id);
    }
}
