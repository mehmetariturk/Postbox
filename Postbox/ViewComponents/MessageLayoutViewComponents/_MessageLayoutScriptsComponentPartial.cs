using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents.MessageLayoutViewComponents
{
    public class _MessageLayoutScriptsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
