using cf.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllOrderWithDetailAsync();
        Task<Order> GetByIdOrderWithDetailAsync(int id);

    }
}
