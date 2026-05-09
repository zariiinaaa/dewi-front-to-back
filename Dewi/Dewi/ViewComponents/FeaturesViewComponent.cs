using Microsoft.AspNetCore.Mvc;

namespace Dewi.ViewComponents
{
    public class FeaturesViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
