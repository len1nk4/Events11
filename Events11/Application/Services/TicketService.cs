using Events11.Domain.Entities;
using Events11.Infrastructure.SQL_Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events11.Application.Services
{
    public class TicketService
    {
        private readonly TicketRepository ticketRepository;

        public TicketService(TicketRepository ticketRepository)
        {
            this.ticketRepository = ticketRepository;
        }

        public string GenerateTicket(int registrationId)
        {
            if (registrationId <= 0)
                throw new Exception("Invalid registration id.");

            string code =
                Guid.NewGuid().ToString();

            Ticket ticket =
                new Ticket(registrationId, code);

            ticketRepository.Add(ticket);

            return code;
        }

        public bool ValidateTicket(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new Exception("Ticket code is required.");

            return ticketRepository.IsValid(code);
        }
    }
}
