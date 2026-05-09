using Dewi.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Dewi.ViewComponents
{
    public class HeroViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(HomeVM model)
        {
            return View(model);
        }
    }
}