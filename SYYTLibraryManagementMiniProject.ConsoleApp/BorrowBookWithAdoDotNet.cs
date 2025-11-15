using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace SYYTLibraryManagementMiniProject.ConsoleApp
{
    public class BorrowBookWithAdoDotNet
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
        // READ BORROW LIST
        // **********************************************
        public void BorrowRead()
        {
            SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
            connection.Open();

            string query = @"SELECT b.BorrowId, bk.Title, b.BorrowerName, 
                             b.IssueDate, b.DueDate, b.ReturnDate, b.Status
                             FROM Tbl_Borrow b
                             JOIN Tbl_BookManagement bk ON b.BookId = bk.BookId";

            SqlCommand cmd = new SqlCommand(query, connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);
            connection.Close();

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"{row["BorrowId"]}. {row["Title"]} - {row["BorrowerName"]} ({row["Status"]})");
            }
        }

        // **********************************************
        // ISSUE BOOK
        // **********************************************
        public void IssueBook()
        {
            Console.Write("Enter BookId to issue: ");
            int bookId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Borrower Name: ");
            string borrower = Console.ReadLine();

            SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
            connection.Open();

            // 1. Check quantity
            SqlCommand check = new SqlCommand("SELECT Quantity FROM Tbl_BookManagement WHERE BookId=@id",
                                              connection);
            check.Parameters.AddWithValue("@id", bookId);
            int qty = Convert.ToInt32(check.ExecuteScalar());

            if (qty <= 0)
            {
                Console.WriteLine("Book out of stock.");
                connection.Close();
                return;
            }

            // 2. Decrease quantity
            SqlCommand minus = new SqlCommand(
                "UPDATE Tbl_BookManagement SET Quantity = Quantity - 1 WHERE BookId=@id",
                connection);
            minus.Parameters.AddWithValue("@id", bookId);
            minus.ExecuteNonQuery();

            // 3. Insert borrow record
            SqlCommand insert = new SqlCommand(@"
                INSERT INTO Tbl_Borrow (BookId, BorrowerName, IssueDate, DueDate, Status)
                VALUES (@b, @n, GETDATE(), DATEADD(day, 7, GETDATE()), 'Borrowed')",
                connection);

            insert.Parameters.AddWithValue("@b", bookId);
            insert.Parameters.AddWithValue("@n", borrower);

            int result = insert.ExecuteNonQuery();
            connection.Close();

            Console.WriteLine(result > 0 ? "Book issued successfully." : "Issue failed.");
        }

        // **********************************************
        // RETURN BOOK
        // **********************************************
        public void ReturnBook()
        {
            Console.Write("Enter BorrowId to return: ");
            int borrowId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter BookId: ");
            int bookId = Convert.ToInt32(Console.ReadLine());

            SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
            connection.Open();

            // 1. Update borrow status
            SqlCommand update = new SqlCommand(
                "UPDATE Tbl_Borrow SET ReturnDate=GETDATE(), Status='Returned' WHERE BorrowId=@id",
                connection);
            update.Parameters.AddWithValue("@id", borrowId);
            update.ExecuteNonQuery();

            // 2. Increase quantity
            SqlCommand plus = new SqlCommand(
                "UPDATE Tbl_BookManagement SET Quantity = Quantity + 1 WHERE BookId=@b",
                connection);
            plus.Parameters.AddWithValue("@b", bookId);
            plus.ExecuteNonQuery();

            connection.Close();
            Console.WriteLine("Book returned successfully.");
        }

       
    }
}
