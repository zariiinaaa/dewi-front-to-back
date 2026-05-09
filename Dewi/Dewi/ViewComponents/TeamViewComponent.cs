using Dewi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dewi.ViewComponents
{
    public class TeamViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public TeamViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var teams = await _context.Blogs.Include(x => x.BlogImages).ToListAsync();

            return View(teams);
        }
    }
}