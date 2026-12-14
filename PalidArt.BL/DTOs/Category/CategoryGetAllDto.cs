using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.DTOs.Category
{
    public class CategoryGetAllDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ImageUrl { get; set; } 
    }
}
