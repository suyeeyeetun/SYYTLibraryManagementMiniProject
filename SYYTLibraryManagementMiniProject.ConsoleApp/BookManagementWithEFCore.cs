using System;
using System.Linq;
using SYYTLibraryManagementMiniProject.Database.AppDbContextModels;

namespace SYYTLibraryManagementMiniProject.ConsoleApp
{
    public class BookManagementWithEFCore
    {
        private readonly AppDbContext _context;

        public BookManagementWithEFCore()
        {
            _context = new AppDbContext();
        }

        // **********************************************
        // READ BOOKS
        // **********************************************
        public void BookRead()
        {
            var books = _context.TblBookManagements
                                .Where(b => b.DeleteFlag == false)
                                .ToList();

            foreach (var book in books)
            {
                Console.WriteLine($"{book.BookId}. {book.Title} by {book.Author} ({book.Quantity} left)");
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

            var book = new TblBookManagement
            {
                Title = title,
                Author = author,
                Category = category,
                Quantity = qty,
                CreateDateTime = DateTime.Now,
                DeleteFlag = false
            };

            _context.TblBookManagements.Add(book);
            int result = _context.SaveChanges();

            Console.WriteLine(result > 0 ? "Book created successfully." : "Failed to create book.");
        }

        // **********************************************
        // UPDATE BOOK
        // **********************************************
        public void BookUpdate()
        {
            Console.Write("Enter BookId to update: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var book = _context.TblBookManagements.FirstOrDefault(b => b.BookId == id && b.DeleteFlag == false);

            if (book == null)
            {
                Console.WriteLine("Book not found!");
                return;
            }

            Console.Write("Enter New Title: ");
            book.Title = Console.ReadLine();

            Console.Write("Enter New Author: ");
            book.Author = Console.ReadLine();

            Console.Write("Enter New Category: ");
            book.Category = Console.ReadLine();

            Console.Write("Enter New Quantity: ");
            book.Quantity = Convert.ToInt32(Console.ReadLine());

            book.ModifiedDateTime = DateTime.Now;

            int result = _context.SaveChanges();
            Console.WriteLine(result > 0 ? "Book updated." : "Update failed.");
        }

        // **********************************************
        // SOFT DELETE BOOK
        // **********************************************
        public void BookDelete()
        {
            Console.Write("Enter BookId to delete: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var book = _context.TblBookManagements.FirstOrDefault(b => b.BookId == id && b.DeleteFlag == false);

            if (book == null)
            {
                Console.WriteLine("Book not found!");
                return;
            }

            book.DeleteFlag = true;
            book.ModifiedDateTime = DateTime.Now;

            int result = _context.SaveChanges();
            Console.WriteLine(result > 0 ? "Book deleted." : "Delete failed.");
        }
    }
}
