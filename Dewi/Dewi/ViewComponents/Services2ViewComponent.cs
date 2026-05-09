using Microsoft.AspNetCore.Mvc;

namespace NewEvent.ViewComponents
{
    public class Services2ViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}