using DemoWeek2.AppData;
using DemoWeek2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DemoWeek2.Components
{
    public class CategoryViewComponent : ViewComponent
    {
        private readonly AppDBContext _context;
        public CategoryViewComponent(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Category> categories = await this._context.Categories.ToListAsync();
            return View(categories);
        }
    }
}
