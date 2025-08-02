using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.DTOs.ResponseDtos
{
    public static class OrderStatus
    {
        public const string Hazirlanir = "Verilmis sifaris hazirlanir";
        public const string Hazir = "Verilmis sifaris hazirdir";
        public const string TeslimEdildi = "Verilmis sifaris musteriye teslim edildi";
        public const string LeqvEdildi = "Verilmis sifaris musteri terefinden leqv edildi";   
        public const string Odenildi = "Verilmis sifarisin mebleqi musteri terefinden odenildi:";   
        
    }
}
