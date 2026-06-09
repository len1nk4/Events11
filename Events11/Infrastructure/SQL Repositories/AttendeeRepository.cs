using Events11.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace Events11.Infrastructure.SQL_Repositories
{
    public class AttendeeRepository
    {
        private readonly string connectionString;

        public AttendeeRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void Add(Attendee attendee)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"INSERT INTO Attendees
        (FirstName, LastName, Email)
        VALUES
        (@FirstName,@LastName,@Email)";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", attendee.FirstName);
            command.Parameters.AddWithValue("@LastName", attendee.LastName);
            command.Parameters.AddWithValue("@Email", attendee.Email);

            command.ExecuteNonQuery();
        }

        public Attendee GetById(int id)
        {
            // TODO
            return null;
        }
    }
}
