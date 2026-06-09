using Events11.Application.Interfaces;
using Events11.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events11.Application.Services
{
    public class TicketTypeService
    {
        private readonly ITicketTypeRepository ticketTypeRepository;

        public TicketTypeService(
            ITicketTypeRepository ticketTypeRepository)
        {
            this.ticketTypeRepository = ticketTypeRepository;
        }

        public void AddTicketType(TicketType ticketType)
        {
            if (ticketType == null)
                throw new Exception("Ticket type cannot be null.");

            ticketTypeRepository.Add(ticketType);
        }

        public void UpdateTicketType(TicketType ticketType)
        {
            if (ticketType == null)
                throw new Exception("Ticket type cannot be null.");

            ticketTypeRepository.Update(ticketType);
        }

        public TicketType GetById(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid ticket type id.");

            TicketType ticketType =
                ticketTypeRepository.GetById(id);

            if (ticketType == null)
                throw new Exception("Ticket type not found.");

            return ticketType;
        }
    }
}
