using Events11.Domain.Entities;
using Events11.Infrastructure.SQL_Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events11.Application.Services
{
    public class AttendeeService
    {
        private readonly AttendeeRepository attendeeRepository;

        public AttendeeService(
            AttendeeRepository attendeeRepository)
        {
            this.attendeeRepository = attendeeRepository;
        }

        public void AddAttendee(Attendee attendee)
        {
            if (attendee == null)
                throw new Exception("Attendee cannot be null.");

            attendeeRepository.Add(attendee);
        }

        public Attendee GetAttendeeById(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid attendee id.");

            Attendee attendee =
                attendeeRepository.GetById(id);

            if (attendee == null)
                throw new Exception("Attendee not found.");

            return attendee;
        }
    }
}
