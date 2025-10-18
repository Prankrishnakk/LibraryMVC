using LibraryMVC.Context;
using LibraryMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers
{
    public class MembersController : Controller
    {
        private readonly LibraryContext _context;
        public MembersController(LibraryContext context) => _context = context;

        public IActionResult Index() => View(_context.Members.ToList());

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
