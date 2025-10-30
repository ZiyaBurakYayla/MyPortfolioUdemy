using Microsoft.AspNetCore.Mvc;

namespace MyPortfolioUdemy.Views.Shared.Components
{
    public class _StatisticComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
