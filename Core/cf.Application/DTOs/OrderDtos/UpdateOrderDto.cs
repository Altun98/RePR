using cf.Application.DTOs.OrderItemDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.DTOs.OrderDtos
{
    public class UpdateOrderDto
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        // public decimal TotalPrice { get; set; }
        //  public DateTime? CreatedAt { get; set; }
        // public DateTime UpdateAt { get; set; } = DateTime.Now;
        //public string Status { get; set; }
        public List<UpdateOrderItemDto> OrderItems { get; set; }
    }
}
