using Events11.Domain.Entities;

namespace Events11.Application.Interfaces
{
    public interface IRegistrationRepository
    {
        void Register(Registration registration);

        void CancelRegistration(int registrationId);

        int GetRegistrationsCount(int eventId);

        Registration GetById(int id);
    }
}
