using CajaMenu.Services;
using Microsoft.AspNetCore.Mvc;

namespace CajaMenu.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("GetImageUrl/{cajaId}/{id}")]
        public IActionResult GetImageUrl(int cajaId, int id)
        {
            // Lógica para obtener la URL de la imagen basada en el id del producto
            var imageUrl = _productService.GetProductImagenById(cajaId, id);
            return Ok(new { imageUrl = $"data:image/jpeg;base64,{imageUrl}" });
        }
    }

}
