using Events11.Domain.Entities;
using Events11.Infrastructure.SQL_Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events11.Application.Services
{
    public class OrganizerService
    {
        private readonly OrganizerRepository organizerRepository;

        public OrganizerService(
            OrganizerRepository organizerRepository)
        {
            this.organizerRepository = organizerRepository;
        }

        public void AddOrganizer(Organizer organizer)
        {
            if (organizer == null)
                throw new Exception("Organizer cannot be null.");

            organizerRepository.Add(organizer);
        }

        public Organizer GetOrganizerById(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid organizer id.");

            Organizer organizer =
                organizerRepository.GetById(id);

            if (organizer == null)
                throw new Exception("Organizer not found.");

            return organizer;
        }
    }
}
