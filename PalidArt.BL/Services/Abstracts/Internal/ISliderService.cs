using PalidArt.BL.DTOs.Slider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.Services.Abstracts.Internal
{
    public interface ISliderService
    {
        Task<List<SliderGetAllDto>> GetAll();
        Task<SliderGetByIdDto?> GetById(Guid id);
    }
}
