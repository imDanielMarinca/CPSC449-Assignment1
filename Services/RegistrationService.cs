using EventManagement.Api.Models;
using EventManagement.Api.Repositories;
public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEventRepository _eventRepository;

    public RegistrationService(
        IRegistrationRepository registrationRepository,
        IUserRepository userRepository,
        IEventRepository eventRepository)
    {
        _registrationRepository = registrationRepository;
        _userRepository = userRepository;
        _eventRepository = eventRepository;
    }

    public async Task<Registration> CreateAsync(Guid eventId, Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found");

        var evnt = _eventRepository.GetById(eventId);
        if (evnt == null)
            throw new Exception("Event not found");

        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            UserId = userId,
            RegisteredAt = DateTime.UtcNow,
            Status = "Registered"
        };

        return await _registrationRepository.AddAsync(registration);
    }
}