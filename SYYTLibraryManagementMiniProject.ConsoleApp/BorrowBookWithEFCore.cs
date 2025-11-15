using System;
using System.Linq;
using SYYTLibraryManagementMiniProject.Database.AppDbContextModels;

namespace SYYTLibraryManagementMiniProject.ConsoleApp
{
    public class BorrowBookWithEFCore
    {
        private readonly AppDbContext _context;

        public BorrowBookWithEFCore()
        {
            _context = new AppDbContext();
        }

        // **********************************************
        // READ BORROW LIST
        // **********************************************
        public void BorrowRead()
        {
            var borrowList = _context.TblBorrows
                .Join(_context.TblBookManagements,
                      b => b.BookId,
                      bk => bk.BookId,
                      (b, bk) => new
                      {
                          b.BorrowId,
                          bk.Title,
                          b.BorrowerName,
                          b.IssueDate,
                          b.DueDate,
                          b.ReturnDate,
                          b.Status
                      })
                .ToList();

            foreach (var item in borrowList)
            {
                Console.WriteLine($"{item.BorrowId}. {item.Title} - {item.BorrowerName} ({item.Status})");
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

            var book = _context.TblBookManagements.FirstOrDefault(b => b.BookId == bookId);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            if (book.Quantity <= 0)
            {
                Console.WriteLine("Book out of stock.");
                return;
            }

            // Reduce stock
            book.Quantity -= 1;

            // Insert borrow record
            var borrow = new TblBorrow
            {
                BookId = bookId,
                BorrowerName = borrowerName,
                IssueDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
                Status = "Borrowed"
            };

            _context.TblBorrows.Add(borrow);

            int result = _context.SaveChanges();

            Console.WriteLine(result > 0 ? "Book issued successfully." : "Issue failed.");
        }

        // **********************************************
        // RETURN BOOK
        // **********************************************
        public void ReturnBook()
        {
            Console.Write("Enter BorrowId: ");
            int borrowId = Convert.ToInt32(Console.ReadLine());

            var borrow = _context.TblBorrows.FirstOrDefault(b => b.BorrowId == borrowId);

            if (borrow == null)
            {
                Console.WriteLine("Borrow record not found.");
                return;
            }

            var book = _context.TblBookManagements.FirstOrDefault(b => b.BookId == borrow.BookId);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            // Update borrow record
            borrow.ReturnDate = DateTime.Now;
            borrow.Status = "Returned";

            // Increase book quantity
            book.Quantity += 1;

            _context.SaveChanges();

            Console.WriteLine("Book returned successfully.");
        }
    }
}
