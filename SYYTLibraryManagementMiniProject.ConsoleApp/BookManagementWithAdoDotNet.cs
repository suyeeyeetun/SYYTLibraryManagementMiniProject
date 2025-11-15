using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace SYYTLibraryManagementMiniProject.ConsoleApp
{
    public class BookManagementWithAdoDotNet
    {
        SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "Batch3MiniPOS",
            UserID = "sa",
            Password = "sasa@123",
            TrustServerCertificate = true
        };

        // **********************************************
        // READ BOOKS
        // **********************************************
        public void BookRead()
        {
            SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
            connection.Open();

            string query = @"SELECT [BookId], [Title], [Author], [Category], 
                             [Quantity], [CreateDateTime], [ModifiedDateTime]
                             FROM Tbl_BookManagement WHERE DeleteFlag = 0";

            SqlCommand cmd = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            connection.Close();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];
                Console.WriteLine($"{row["BookId"]}. {row["Title"]} by {row["Author"]} ({row["Quantity"]} left)");
            }
        }

        // **********************************************
        // CREATE BOOK
        // **********************************************
        public void BookCreate()
        {
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter Author: ");
            string author = Console.ReadLine();

            Console.Write("Enter Category: ");
            string category = Console.ReadLine();

            Console.Write("Enter Quantity: ");
            int qty = Convert.ToInt32(Console.ReadLine());

            SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
            connection.Open();

            string query = @"INSERT INTO Tbl_BookManagement
                             (Title, Author, Category, Quantity, CreateDateTime, DeleteFlag)
                             VALUES
                             (@t, @a, @c, @q, GETDATE(), 0)";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@t", title);
            cmd.Parameters.AddWithValue("@a", author);
            cmd.Parameters.AddWithValue("@c", category);
            cmd.Parameters.AddWithValue("@q", qty);

            int result = cmd.ExecuteNonQuery();

            connection.Close();

            Console.WriteLine(result > 0 ? "Book created successfully." : "Failed to create book.");
        }

        // **********************************************
        // UPDATE BOOK
        // **********************************************
        public void BookUpdate()
        {
            Console.Write("Enter BookId to update: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter New Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter New Author: ");
            string author = Console.ReadLine();

            Console.Write("Enter New Category: ");
            string category = Console.ReadLine();

            Console.Write("Enter New Quantity: ");
            int qty = Convert.ToInt32(Console.ReadLine());

            SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
            connection.Open();

            string query = @"UPDATE Tbl_BookManagement SET
                                Title=@t,
                                Author=@a,
                                Category=@c,
                                Quantity=@q,
                                ModifiedDateTime=GETDATE()
                             WHERE BookId=@id";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@t", title);
            cmd.Parameters.AddWithValue("@a", author);
            cmd.Parameters.AddWithValue("@c", category);
            cmd.Parameters.AddWithValue("@q", qty);

            int result = cmd.ExecuteNonQuery();
            connection.Close();

            Console.WriteLine(result > 0 ? "Book updated." : "Update failed.");
        }

        // **********************************************
        // SOFT DELETE BOOK
        // **********************************************
        public void BookDelete()
        {
            Console.Write("Enter BookId to delete: ");
            int id = Convert.ToInt32(Console.ReadLine());

            SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
            connection.Open();

            string query = @"UPDATE Tbl_BookManagement SET DeleteFlag = 1, ModifiedDateTime=GETDATE() WHERE BookId=@id";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", id);

            int result = cmd.ExecuteNonQuery();
            connection.Close();

            Console.WriteLine(result > 0 ? "Book deleted." : "Delete failed.");
        }
    }
}
