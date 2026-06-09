using Events11.Domain.Entities;
using Events11.Infrastructure.SQL_Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events11.Application.Services
{
    public class RegistrationService
    {
        private readonly RegistrationRepository registrationRepository;
        private readonly EventRepository eventRepository;
        private readonly AttendeeRepository attendeeRepository;

        public RegistrationService(
            RegistrationRepository registrationRepository,
            EventRepository eventRepository,
            AttendeeRepository attendeeRepository)
        {
            this.registrationRepository = registrationRepository;
            this.eventRepository = eventRepository;
            this.attendeeRepository = attendeeRepository;
        }

        public void Register(
            int attendeeId,
            int eventId)
        {
            Event ev =
                eventRepository.GetById(eventId);

            if (ev == null)
                throw new Exception("Event not found.");

            Attendee attendee =
                attendeeRepository.GetById(attendeeId);

            if (attendee == null)
                throw new Exception("Attendee not found.");

            int registrations =
                registrationRepository
                    .GetRegistrationsCount(eventId);

            if (registrations >= ev.Capacity)
                throw new Exception("Event capacity reached.");

            Registration registration =
                new Registration(eventId, attendeeId);

            registrationRepository.Add(registration);
        }

        public void CancelRegistration(int registrationId)
        {
            if (registrationId <= 0)
                throw new Exception("Invalid registration id.");

            Registration registration =
                registrationRepository.GetById(registrationId);

            if (registration == null)
                throw new Exception("Registration not found.");

            registrationRepository.Delete(registrationId);
        }
    }
}
