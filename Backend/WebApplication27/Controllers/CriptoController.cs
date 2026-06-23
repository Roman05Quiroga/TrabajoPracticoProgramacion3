using WebApplication27.Models;
using WebApplication27.Data;
using WebApplication27.DTOs;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

using System.Text.Json;

namespace WebApplication27.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CriptoController : ControllerBase
    {
        private readonly AppDbContext _context;

        private readonly IHttpClientFactory _httpClientFactory;

        public CriptoController(
            AppDbContext context,
            IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cripto>>> ObtenerCripto()
        {
            return await _context.cripto.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cripto>> ObtenerCriptoPorID(int id)
        {
            var cripto = await _context.cripto.FindAsync(id);

            if (cripto == null)
            {
                return NotFound();
            }

            return cripto;
        }

        [HttpGet("Precios")]
        public async Task<IActionResult> ObtenerPrecios()
        {
            var client = _httpClientFactory.CreateClient();

            var btcJson =
                await client.GetStringAsync(
                    "https://criptoya.com/api/binance/btc/ars"
                );

            var ethJson =
                await client.GetStringAsync(
                    "https://criptoya.com/api/binance/eth/ars"
                );

            var solJson =
                await client.GetStringAsync(
                    "https://criptoya.com/api/binance/sol/ars"
                );

            var btc = JsonDocument.Parse(btcJson);
            var eth = JsonDocument.Parse(ethJson);
            var sol = JsonDocument.Parse(solJson);

            var resultado = new List<CriptoDTO>
    {
        new CriptoDTO
        {
            nombre = "Bitcoin",
            simbolo = "BTC",
            precio = btc.RootElement
                .GetProperty("ask")
                .GetDecimal()
        },

        new CriptoDTO
        {
            nombre = "Ethereum",
            simbolo = "ETH",
            precio = eth.RootElement
                .GetProperty("ask")
                .GetDecimal()
        },

        new CriptoDTO
        {
            nombre = "Solana",
            simbolo = "SOL",
            precio = sol.RootElement
                .GetProperty("ask")
                .GetDecimal()
        }
    };

            return Ok(resultado);
        }
    }
}