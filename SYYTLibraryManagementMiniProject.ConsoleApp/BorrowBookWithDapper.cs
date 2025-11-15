using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Linq;

namespace SYYTLibraryManagementMiniProject.ConsoleApp
{
    public class BorrowBookWithDapper
    {
        SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "Batch3MiniPOS",
            UserID = "sa",
            Password = "sasa@123",
            TrustServerCertificate = true
        };

        private IDbConnection GetConnection()
        {
            return new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
        }

        // **********************************************
        // READ BORROW LIST
        // **********************************************
        public void BorrowRead()
        {
            using (IDbConnection db = GetConnection())
            {
                string query = @"SELECT b.BorrowId, bk.Title, b.BorrowerName, 
                                 b.IssueDate, b.DueDate, b.ReturnDate, b.Status
                                 FROM Tbl_Borrow b
                                 JOIN Tbl_BookManagement bk ON b.BookId = bk.BookId";

                var list = db.Query<dynamic>(query).ToList();

                foreach (var item in list)
                {
                    Console.WriteLine($"{item.BorrowId}. {item.Title} - {item.BorrowerName} ({item.Status})");
                }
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
            string borrowerName = Console.ReadLine();

            using (IDbConnection db = GetConnection())
            {
                // 1. Check quantity
                int qty = db.QueryFirstOrDefault<int>(
                    "SELECT Quantity FROM Tbl_BookManagement WHERE BookId=@BookId",
                    new { BookId = bookId }
                );

                if (qty <= 0)
                {
                    Console.WriteLine("Book out of stock.");
                    return;
                }

                // 2. Reduce stock
                db.Execute(
                    "UPDATE Tbl_BookManagement SET Quantity = Quantity - 1 WHERE BookId=@BookId",
                    new { BookId = bookId }
                );

                // 3. Insert borrowed record
                string insertQuery = @"
                    INSERT INTO Tbl_Borrow 
                    (BookId, BorrowerName, IssueDate, DueDate, Status)
                    VALUES (@BookId, @Borrower, GETDATE(), DATEADD(day, 7, GETDATE()), 'Borrowed')";

                int result = db.Execute(insertQuery, new
                {
                    BookId = bookId,
                    Borrower = borrowerName
                });

                Console.WriteLine(result > 0 ? "Book issued successfully." : "Issue failed.");
            }
        }

        // **********************************************
        // RETURN BOOK
        // **********************************************
        public void ReturnBook()
        {
            Console.Write("Enter BorrowId: ");
            int borrowId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter BookId: ");
            int bookId = Convert.ToInt32(Console.ReadLine());

            using (IDbConnection db = GetConnection())
            {
                // 1. Update borrow record
                db.Execute(
                    "UPDATE Tbl_Borrow SET ReturnDate = GETDATE(), Status='Returned' WHERE BorrowId=@Id",
                    new { Id = borrowId }
                );

                // 2. Increase quantity
                db.Execute(
                    "UPDATE Tbl_BookManagement SET Quantity = Quantity + 1 WHERE BookId=@BookId",
                    new { BookId = bookId }
                );

                Console.WriteLine("Book returned successfully.");
            }
        }

        
    }
}
