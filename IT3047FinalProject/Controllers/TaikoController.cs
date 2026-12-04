using IT3047FinalProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT3047FinalProject.Controllers
{
    public class TaikoController : Controller
    {
        private readonly AppDbContext _context;
        
        public TaikoController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult History() => View();
        public IActionResult Instruments() => View();
        public IActionResult Songs() => View();

        public async Task<IActionResult> Groups()
        {
            var groups = await _context.TaikoGroups.OrderBy(g => g.State).ThenBy(g => g.City).ToListAsync();
            return View(groups);
        }
    }
}
