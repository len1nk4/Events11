using Events11.Domain.Entities;

namespace Events11.Application.Interfaces
{
    public interface ITicketRepository
    {
        void Add(Ticket ticket);

        Ticket GetByCode(string code);

        bool IsValidTicket(string code);
    }
}
