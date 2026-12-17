using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents.AccountLayoutViewComponents
{
    public class _AccountLayoutBackgroundComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
