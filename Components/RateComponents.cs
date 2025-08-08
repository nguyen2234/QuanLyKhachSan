using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Models;
using Microsoft.AspNetCore.Mvc;

namespace ks.Components
{
    [ViewComponent(Name = "Rate")]
    public class RateComponents : ViewComponent
    {
        private readonly DataContext _context;
        public RateComponents(DataContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listOfRate = (from m in _context.rates
                              where (m.IsActive == true)
                              select m).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default", listOfRate));
        }
    }
}