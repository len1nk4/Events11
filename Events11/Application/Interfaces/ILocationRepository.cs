using Events11.Domain.Entities;

namespace Events11.Application.Interfaces
{
    public interface ILocationRepository
    {
        void Add(Location location);
        void Update(Location location);

        Location GetById(int id);
        IEnumerable<Location> GetAll();

        bool IsLocationAvailable(
            int venueId,
            DateTime startDate,
            DateTime endDate);

        IEnumerable<Event> GetLocationOccupancy(int locationId);
    }
}
