using Microsoft.AspNetCore.Mvc;

namespace Dewi.ViewComponents
{
    public class ClientsViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
