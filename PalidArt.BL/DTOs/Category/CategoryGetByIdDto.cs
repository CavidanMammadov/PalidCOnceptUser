using PalidArt.BL.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.DTOs.Category
{
    public class CategoryGetByIdDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public ICollection<ProductCategoryDto> Products { get; set; } = new List<ProductCategoryDto>();
    }
}
