using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;

namespace MyPortfolioUdemy.ViewComponents
{
    public class _FeatureComponentPartial : ViewComponent
    {
        MyPortfolioContext _Context = new MyPortfolioContext();

        public IViewComponentResult Invoke()
        {
            var values = _Context.Features.ToList();
            return View(values);
        }
    }
}
