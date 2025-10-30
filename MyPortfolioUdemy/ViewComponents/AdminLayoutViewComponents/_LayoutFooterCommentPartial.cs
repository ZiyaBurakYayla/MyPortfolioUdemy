using Microsoft.AspNetCore.Mvc;

namespace MyPortfolioUdemy.ViewComponents.AdminLayoutViewComponents
{
    public class _LayoutFooterCommentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
