using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents
{
    public class _AccountLayoutBackgroundComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
