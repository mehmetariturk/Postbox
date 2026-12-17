using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents.AccountLayoutViewComponents
{
    public class _AccountLayoutStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
