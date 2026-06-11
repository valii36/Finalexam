
using FinalTask100.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalTask100.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        

        public async  Task<IActionResult> Index()
        {
            var feature = await _context.Features.ToListAsync();
            return View(feature);
        }

        
    }
}
