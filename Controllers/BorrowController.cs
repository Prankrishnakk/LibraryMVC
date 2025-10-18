using LibraryMVC.Context;
using LibraryMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Controllers
{
    public class BorrowController : Controller
    {
        private readonly LibraryContext _context;
        private const decimal FinePerDay = 10;

        public BorrowController(LibraryContext context) => _context = context;

        public IActionResult Index()
        {
            var records = _context.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.Member)
                .ToList();
            return View(records);
        }

        public IActionResult Borrow(int bookId, int memberId)
        {
            var book = _context.Books.Find(bookId);
            if (book == null || book.AvailableCopies <= 0)
                return BadRequest("Book not available");

            var record = new BorrowRecord
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7)
            };

            book.AvailableCopies--;
            _context.BorrowRecords.Add(record);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Return(int id)
        {
            var record = _context.BorrowRecords
                .Include(r => r.Book)
                .FirstOrDefault(r => r.Id == id);

            if (record == null) return NotFound();

            record.ReturnDate = DateTime.Now;
            if (record.ReturnDate > record.DueDate)
            {
                var lateDays = (record.ReturnDate.Value - record.DueDate).Days;
                record.Fine = lateDays * FinePerDay;
            }

            record.Book.AvailableCopies++;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
