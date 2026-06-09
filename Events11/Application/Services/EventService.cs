using Events11.Domain.Entities;
using Events11.Infrastructure.SQL_Repositories;

namespace Events11.Application.Services
{
    public class EventService
    {
        private readonly EventRepository eventRepository;
        private readonly LocationRepository locationRepository;

        public EventService(
            EventRepository eventRepository,
            LocationRepository locationRepository)
        {
            this.eventRepository = eventRepository;
            this.locationRepository = locationRepository;
        }

        public void CreateEvent(Event eventEntity)
        {
            if (eventEntity == null)
                throw new Exception("Event cannot be null.");

            bool isAvailable =
                locationRepository.IsLocationAvailable(
                    eventEntity.LocationId,
                    eventEntity.Date);

            if (!isAvailable)
                throw new Exception("Location is already booked.");

            eventRepository.Add(eventEntity);
        }

        public void UpdateEvent(Event eventEntity)
        {

            if (eventEntity == null)
                throw new Exception("Event cannot be null.");

            Event existingEvent =
                eventRepository.GetById(eventEntity.Id);

            if (existingEvent == null)
                throw new Exception("Event not found.");

            eventRepository.Update(eventEntity);
        }

        public void DeleteEvent(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid event id.");

            Event existingEvent =
                eventRepository.GetById(id);

            if (existingEvent == null)
                throw new Exception("Event not found.");

            eventRepository.Delete(id);
        }

        public Event GetEventById(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid event id.");

            Event ev =
                eventRepository.GetById(id);

            if (ev == null)
                throw new Exception("Event not found.");

            return ev;
        }
    }
}
