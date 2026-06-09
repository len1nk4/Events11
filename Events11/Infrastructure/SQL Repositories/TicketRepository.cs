using Events11.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace Events11.Infrastructure.SQL_Repositories
{
    public class TicketRepository
    {
        private readonly string connectionString;

        public TicketRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void Add(Ticket ticket)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"INSERT INTO Tickets
        (Code, Status)
        VALUES
        (@Code,@Status)";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Code", ticket.Code);
            command.Parameters.AddWithValue("@Status", ticket.Status);

            command.ExecuteNonQuery();
        }

        public bool IsValid(string code)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query =
            @"SELECT COUNT(*)
          FROM Tickets
          WHERE Code=@Code";

            SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Code", code);

            int count =
                (int)command.ExecuteScalar();

            return count > 0;
        }
    }
}
