using Events11.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace Events11.Infrastructure.SQL_Repositories
{
    public class OrganizerRepository
    {
        private readonly string connectionString;

        public OrganizerRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void Add(Organizer organizer)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"INSERT INTO Organizers
        (Name)
        VALUES
        (@Name)";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", organizer.Name);

            command.ExecuteNonQuery();
        }

        public Organizer GetById(int id)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
                "SELECT * FROM Organizers WHERE Id = @Id";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader =
                command.ExecuteReader();

            if (reader.Read())
            {
                string name =
                    reader["Name"].ToString();

                string phone =
                    reader["ContactNumber"].ToString();

                return new Organizer(name, phone);
            }

            return null;
        }
    }
}
