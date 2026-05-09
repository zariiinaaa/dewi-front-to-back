
using Dewi.Data;
using Microsoft.AspNetCore.Mvc;

namespace Dewi.ViewComponents
{
    public class PortfolioViewComponent:ViewComponent
    {
        private readonly AppDbContext _context;
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
