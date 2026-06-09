using Events11.Domain.Entities;

namespace Events11.Application.Interfaces
{
    public interface IOrganizerRepository
    {
        void Add(Organizer organizer);

        Organizer GetById(int id);

        IEnumerable<Organizer> GetAll();
    }
}
