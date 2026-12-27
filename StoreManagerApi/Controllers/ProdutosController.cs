using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreManagerApi.Data;
using StoreManagerApi.Models;

namespace StoreManagerApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProdutosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    // Leitura pública para a vitrine.
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
    {
        return await _context.Produtos
            .Include(p => p.Variantes)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<Produto>> GetProduto(int id)
    {
        var produto = await _context.Produtos
            .Include(p => p.Variantes)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produto == null) return NotFound();
        return produto;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Produto>> PostProduto(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, produto);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutProduto(int id, Produto produto)
    {
        if (id != produto.Id) return BadRequest();

        var produtoExistente = await _context.Produtos
            .Include(p => p.Variantes)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produtoExistente == null) return NotFound();

        produtoExistente.Nome = produto.Nome;
        produtoExistente.Categoria = produto.Categoria;
        produtoExistente.PrecoCusto = produto.PrecoCusto;
        produtoExistente.PrecoVenda = produto.PrecoVenda;
        produtoExistente.FotoUrl = produto.FotoUrl;
        produtoExistente.FotoSecundariaUrl = produto.FotoSecundariaUrl;
        produtoExistente.FotoTerciariaUrl = produto.FotoTerciariaUrl;
        produtoExistente.FotoQuartaUrl = produto.FotoQuartaUrl;

        if (produtoExistente.Variantes != null)
            _context.Variantes.RemoveRange(produtoExistente.Variantes);

        if (produto.Variantes != null)
        {
            foreach (var variante in produto.Variantes)
            {
                variante.Id = 0;
                variante.ProdutoId = id;
                produtoExistente.Variantes.Add(variante);
            }
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Produtos.AnyAsync(p => p.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }
}
