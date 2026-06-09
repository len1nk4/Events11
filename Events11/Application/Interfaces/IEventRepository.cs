using Events11.Domain.Entities;

namespace Events11.Application.Interfaces
{
    public interface IEventRepository
    {
        void Add(Event eventEntity);
        void Update(Event eventEntity);
        void Delete(int id);

        Event GetById(int id);

        IEnumerable<Event> GetAll();
        IEnumerable<Event> SearchByName(string name);
        IEnumerable<Event> FilterByDate(DateTime date);
        IEnumerable<Event> FilterByType(string type);

        IEnumerable<Event> GetUpcomingEvents();
        IEnumerable<Event> GetMostVisitedEvents();
    }
}
