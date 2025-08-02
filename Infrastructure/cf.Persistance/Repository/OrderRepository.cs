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
    public class OrderRepository(AppDbContext _context) : IOrderRepository
    {
        public async Task<List<Order>> GetAllOrderWithDetailAsync()
        {
            var result = await _context.Orders.Include(x => x.OrderItems).ThenInclude(x => x.MenuItem).ToListAsync();
            return result;
        }

        public async Task<Order> GetByIdOrderWithDetailAsync(int orderid)
        {
            var result = await _context.Orders.Include(x => x.OrderItems)
                .ThenInclude(x => x.MenuItem)
                .ThenInclude(x => x.Category)
                .FirstOrDefaultAsync(x=>x.Id==orderid);

            return result;
        }
    }
}
