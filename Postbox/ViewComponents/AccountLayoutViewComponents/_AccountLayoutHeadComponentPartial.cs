using Microsoft.AspNetCore.Mvc;

namespace Postbox.ViewComponents.AccountLayoutViewComponents
{
    public class _AccountLayoutHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
