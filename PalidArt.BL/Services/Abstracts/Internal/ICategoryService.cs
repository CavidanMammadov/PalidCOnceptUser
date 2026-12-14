using PalidArt.BL.DTOs.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface ICategoryService
{
    Task<List<CategoryGetAllDto>> GetAll(string langCode = "az");
    Task<CategoryGetByIdDto?> GetById(Guid id, string langCode = "az");
    Task<List<CategoryGetAllDto>> GetFilteredCategories(string langCode = "az");
}


