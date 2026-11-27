using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceApp.Infrastructure.ImageProcessing.Interfaces
{
    public interface IImageResizer
    {
        Task<byte[]> ResizeImageAsync(Stream inputImage, int width, int height);
        
        Task<byte[]> ResizeImageAsync(Stream inputImage);
    }
}
