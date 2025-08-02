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
    public class TableRepository : ITableRepository
    {
        private readonly AppDbContext _context;
        public TableRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Table>> GetAllActiveTablesAsync()
        {
            var values = await _context.Tables.Where(t => t.IsActive == true).ToListAsync();
            return values;
        }

        public async Task<List<Table>> GetByTableCodesAsync(string tableCode)
        {
            var values = await _context.Tables.Where(x => x.TableCode == tableCode).ToListAsync();
            return values;
        }

        public async Task<Table> GetByTableNumberAsync(int tableNumber)
        {
            var value = await _context.Tables.FirstOrDefaultAsync(x => x.TableNumber == tableNumber);
            return value;
        }
    }
}
