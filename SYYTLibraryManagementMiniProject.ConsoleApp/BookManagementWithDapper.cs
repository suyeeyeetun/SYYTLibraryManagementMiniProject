using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace SYYTLibraryManagementMiniProject.ConsoleApp
{
    public class BookManagementWithDapper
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
        // READ BOOKS
        // **********************************************
        public void BookRead()
        {
            using (IDbConnection db = GetConnection())
            {
                string query = @"SELECT [BookId], [Title], [Author], [Category], 
                                 [Quantity], [CreateDateTime], [ModifiedDateTime]
                                 FROM Tbl_BookManagement WHERE DeleteFlag = 0";

                var books = db.Query<dynamic>(query).ToList();

                foreach (var book in books)
                {
                    Console.WriteLine($"{book.BookId}. {book.Title} by {book.Author} ({book.Quantity} left)");
                }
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

            using (IDbConnection db = GetConnection())
            {
                string query = @"INSERT INTO Tbl_BookManagement
                                 (Title, Author, Category, Quantity, CreateDateTime, DeleteFlag)
                                 VALUES
                                 (@Title, @Author, @Category, @Quantity, GETDATE(), 0)";

                int result = db.Execute(query, new
                {
                    Title = title,
                    Author = author,
                    Category = category,
                    Quantity = qty
                });

                Console.WriteLine(result > 0 ? "Book created successfully." : "Failed to create book.");
            }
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

            using (IDbConnection db = GetConnection())
            {
                string query = @"UPDATE Tbl_BookManagement SET
                                    Title=@Title,
                                    Author=@Author,
                                    Category=@Category,
                                    Quantity=@Quantity,
                                    ModifiedDateTime=GETDATE()
                                 WHERE BookId=@BookId";

                int result = db.Execute(query, new
                {
                    BookId = id,
                    Title = title,
                    Author = author,
                    Category = category,
                    Quantity = qty
                });

                Console.WriteLine(result > 0 ? "Book updated." : "Update failed.");
            }
        }

        // **********************************************
        // SOFT DELETE BOOK
        // **********************************************
        public void BookDelete()
        {
            Console.Write("Enter BookId to delete: ");
            int id = Convert.ToInt32(Console.ReadLine());

            using (IDbConnection db = GetConnection())
            {
                string query = @"UPDATE Tbl_BookManagement 
                                 SET DeleteFlag = 1, ModifiedDateTime = GETDATE() 
                                 WHERE BookId = @BookId";

                int result = db.Execute(query, new { BookId = id });

                Console.WriteLine(result > 0 ? "Book deleted." : "Delete failed.");
            }
        }
    }
}
