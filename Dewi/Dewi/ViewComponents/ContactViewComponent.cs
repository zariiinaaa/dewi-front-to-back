using Microsoft.AspNetCore.Mvc;

namespace Dewi.ViewComponents
{
    public class ContactViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
