using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents.MessageLayoutViewComponents
{
    public class _MessageLayoutHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
