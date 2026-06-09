using Events11.Domain.Entities;
using Events11.Infrastructure.SQL_Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events11.Application.Services
{
    public class LocationService
    {
        private readonly LocationRepository locationRepository;

        public LocationService(
            LocationRepository locationRepository)
        {
            this.locationRepository = locationRepository;
        }

        public void AddLocation(Location location)
        {
            if (location == null)
                throw new Exception("Location cannot be null.");

            locationRepository.Add(location);
        }

        public void UpdateLocation(Location location)
        {
            if (location == null)
                throw new Exception("Location cannot be null.");

            locationRepository.Update(location);
        }

        public bool CheckAvailability(
            int locationId,
            DateTime eventDate)
        {
            if (locationId <= 0)
                throw new Exception("Invalid location id.");

            return locationRepository
                .IsLocationAvailable(locationId, eventDate);
        }
    }
}
