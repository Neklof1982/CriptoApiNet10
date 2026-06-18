using CriptoApiNet10.Aplication;
using Microsoft.AspNetCore.Mvc;

namespace CriptoApiNet10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CryptoController : ControllerBase
    {
        private readonly ICryptoPriceService _cryptoPriceService;

        public CryptoController(ICryptoPriceService cryptoPriceService)
        {
            _cryptoPriceService = cryptoPriceService;
        }

        // GET /api/crypto
        // Responde con un DTO (Data Transfer Object) que contiene los precios actuales de las criptomonedas.
        [HttpGet]
        public async Task<ActionResult<GetGryptoPricesResponse>> GetAll(CancellationToken cToken)
        {
            var response = await _cryptoPriceService.GetCryptoPricesAsync(cToken);
            return Ok(response); // <- Response, no DTO, no dominio  
        }
    }
}