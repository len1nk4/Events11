using Events11.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace Events11.Infrastructure.SQL_Repositories
{
    public class LocationRepository
    {
        private readonly string connectionString;

        public LocationRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void Add(Location location)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"INSERT INTO Locations
        (Name, Capacity)
        VALUES
        (@Name,@Capacity)";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", location.Name);
            command.Parameters.AddWithValue("@Capacity", location.Capacity);

            command.ExecuteNonQuery();
        }

        public void Update(Location location)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"UPDATE Locations
          SET Name=@Name,
              Capacity=@Capacity
          WHERE Id=@Id";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", location.Id);
            command.Parameters.AddWithValue("@Name", location.Name);
            command.Parameters.AddWithValue("@Capacity", location.Capacity);

            command.ExecuteNonQuery();
        }

        public bool IsLocationAvailable(
            int locationId,
            DateTime eventDate)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"SELECT COUNT(*)
          FROM Events
          WHERE LocationId=@LocationId
          AND EventDate=@EventDate";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocationId", locationId);
            command.Parameters.AddWithValue("@EventDate", eventDate);

            int count =
                (int)command.ExecuteScalar();

            return count == 0;
        }
    }
}
