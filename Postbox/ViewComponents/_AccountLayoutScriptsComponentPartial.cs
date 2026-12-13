using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents
{
    public class _AccountLayoutScriptsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
