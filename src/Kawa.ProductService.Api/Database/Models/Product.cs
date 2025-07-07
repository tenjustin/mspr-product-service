using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kawa.ProductService.ServiceDefaults.Database.Models
{
    public class Product
    {
        public string Id { get; set; } = default!;
        public string Nom { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string? Couleur { get; set; }
        public decimal Prix { get; set; }
        public int Stock { get; set; }  // 0 = rupture
        public DateTime CreatedAt { get; set; }
    }

}
