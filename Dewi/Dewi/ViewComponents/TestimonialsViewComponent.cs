using Microsoft.AspNetCore.Mvc;

namespace Dewi.ViewComponents
{
    public class TestimonialsViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
