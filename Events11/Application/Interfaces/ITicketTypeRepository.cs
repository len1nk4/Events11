using Events11.Domain.Entities;

namespace Events11.Application.Interfaces
{
    public interface ITicketTypeRepository
    {
        void Add(TicketType ticketType);

        void Update(TicketType ticketType);

        TicketType GetById(int id);

        IEnumerable<TicketType> GetAll();
    }
}
