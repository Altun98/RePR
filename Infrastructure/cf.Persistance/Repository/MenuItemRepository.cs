using cf.Application.Interfaces;
using cf.Domain.Entities;
using cf.Persistance.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Persistance.Repository
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly AppDbContext _context;
        public MenuItemRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<MenuItem>> GetMenuItemFilterCategoryIdAsync(int categoryId)
        {
            var result = await _context.MenuItems.Where(x => x.CategoryId==categoryId).ToListAsync();
            return result;
        }
    }
}
