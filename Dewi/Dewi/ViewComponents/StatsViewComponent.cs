using Microsoft.AspNetCore.Mvc;

namespace Dewi.ViewComponents
{
    public class StatsViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
