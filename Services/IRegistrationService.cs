using EventManagement.Api.Models;
using System;
using System.Threading.Tasks;

public interface IRegistrationService
{
    Task<Registration> CreateAsync(Guid eventId, Guid userId);
}