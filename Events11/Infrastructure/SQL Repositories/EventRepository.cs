using Events11.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace Events11.Infrastructure.SQL_Repositories
{
    public class EventRepository
    {
        private readonly string connectionString;

        public EventRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void Add(Event eventEntity)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"INSERT INTO Events
        (Name, EventDate, Capacity, LocationId, OrganizerId)
        VALUES
        (@Name,@EventDate,@Capacity,@LocationId,@OrganizerId)";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", eventEntity.Name);
            command.Parameters.AddWithValue("@EventDate", eventEntity.Date);
            command.Parameters.AddWithValue("@Capacity", eventEntity.Capacity);
            command.Parameters.AddWithValue("@LocationId", eventEntity.LocationId);
            command.Parameters.AddWithValue("@OrganizerId", eventEntity.OrganizerId);

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
                "DELETE FROM Events WHERE Id=@Id";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            command.ExecuteNonQuery();
        }
        public void Update(Event eventEntity)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"UPDATE Events
      SET Name = @Name,
          EventDate = @EventDate,
          Capacity = @Capacity,
          LocationId = @LocationId,
          OrganizerId = @OrganizerId
      WHERE Id = @Id";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", eventEntity.Id);
            command.Parameters.AddWithValue("@Name", eventEntity.Name);
            command.Parameters.AddWithValue("@EventDate", eventEntity.Date);
            command.Parameters.AddWithValue("@Capacity", eventEntity.Capacity);
            command.Parameters.AddWithValue("@LocationId", eventEntity.LocationId);
            command.Parameters.AddWithValue("@OrganizerId", eventEntity.OrganizerId);

            command.ExecuteNonQuery();
        }
        public Event GetById(int id)
        {
            // TODO
            return null;
        }

        public IEnumerable<Event> SearchByName(string name)
        {
            // TODO
            return new List<Event>();
        }
    }
}
