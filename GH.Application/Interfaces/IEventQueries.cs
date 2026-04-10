using System;
using System.Threading.Tasks;
using GH.Domain.Entities;

namespace GH.Application.Interfaces;

public interface IEventQueries
{
    Task<Event?> GetEventWithAttendeesAsync(Guid id);
}

