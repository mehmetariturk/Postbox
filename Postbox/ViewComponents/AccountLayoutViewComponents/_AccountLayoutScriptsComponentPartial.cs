using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents.AccountLayoutViewComponents
{
    public class _AccountLayoutScriptsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
