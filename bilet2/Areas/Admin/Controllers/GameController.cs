using bilet2.Areas.Admin.ViewModels.Game;
using bilet2.DAL;
using bilet2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace bilet2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GameController : Controller
    {
        private readonly AppDbContext _context;

        public GameController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Game> game = await _context.Games.ToListAsync();
            return View(game);
        }

        //Create
        public IActionResult Create()
        {
            return View();
        }
        
        
        [HttpPost]

        public async Task<IActionResult> Create(CreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            Game game = new Game
            {

                Name =vm.Name,
                Category = vm.Category,
                OldPrice = vm.OldPrice,
                NewPrice = vm.NewPrice,
                Image = vm.Photo.FileName

            };

            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }

    }
}
