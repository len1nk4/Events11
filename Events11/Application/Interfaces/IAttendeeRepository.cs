using Events11.Domain.Entities;

namespace Events11.Application.Interfaces
{
    public interface IAttendeeRepository
    {
        void Add(Attendee attendee);

        Attendee GetById(int id);

        IEnumerable<Attendee> GetByEventId(int eventId);
    }
}
