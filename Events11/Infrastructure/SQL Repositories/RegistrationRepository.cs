using Events11.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace Events11.Infrastructure.SQL_Repositories
{
    public class RegistrationRepository
    {
        private readonly string connectionString;

        public RegistrationRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void Add(Registration registration)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"INSERT INTO Registrations
        (EventId, AttendeeId, RegisteredAt)
        VALUES
        (@EventId,@AttendeeId,@RegisteredAt)";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EventId", registration.EventId);
            command.Parameters.AddWithValue("@AttendeeId", registration.AttendeeId);
            command.Parameters.AddWithValue("@RegisteredAt", registration.RegisteredAt);

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
                "DELETE FROM Registrations WHERE Id=@Id";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            command.ExecuteNonQuery();
        }

        public int GetRegistrationsCount(int eventId)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"SELECT COUNT(*)
          FROM Registrations
          WHERE EventId=@EventId";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@EventId", eventId);

            return (int)command.ExecuteScalar();
        }

        public Registration GetById(int id)
        {
            // TODO
            return null;
        }
    }
}
