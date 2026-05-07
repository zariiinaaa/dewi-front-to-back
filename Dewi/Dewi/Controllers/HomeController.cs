using Dewi.Data;
using Dewi.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Dewi.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        //public async Task<IActionResult> Index()
        //{
        //    var heroInfo = await _context.HeroInfos.FirstOrDefaultAsync();
        //    return View(heroInfo);
        //}

        public IActionResult Index()
        {
            HomeVM vm = new HomeVM
            {
                Hero = _context.Heros.FirstOrDefault(),
                HeroInfo = _context.HeroInfos.FirstOrDefault(),
                //Blog= _context.Blogs.FirstOrDefault(),
                Blog = _context.Blogs.Include(x => x.BlogImages).ToList()
            };

            return View(vm);
        }

    }
}
