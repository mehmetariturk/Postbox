using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents
{
    public class _AccountLayoutHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
