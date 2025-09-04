using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTO
{
   public class ProductDTO
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string Desciption { get; set; }
    
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public DateTime CreateDate { get; set; } 
    }
}
