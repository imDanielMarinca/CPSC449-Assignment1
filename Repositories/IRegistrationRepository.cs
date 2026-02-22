using EventManagement.Api.Models;
using System;
using System.Threading.Tasks;

public interface IRegistrationRepository
{
    Task<Registration> AddAsync(Registration registration);
}