using Microsoft.AspNetCore.Mvc;

namespace Dewi.ViewComponents
{
    public class ServicesViewComponent: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
