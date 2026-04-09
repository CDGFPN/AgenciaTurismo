using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public PacoteTuristico Pacote { get; set; } = new();

    [BindProperty]
    public int[] CidadeIds { get; set; } = Array.Empty<int>();

    public List<CidadeDestino> CidadesDisponiveis { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        await CarregarCidadesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarCidadesAsync();
            return Page();
        }

        _context.PacotesTuristicos.Add(Pacote);
        await _context.SaveChangesAsync();

        foreach (var cidadeId in CidadeIds)
        {
            _context.PacoteDestinos.Add(new PacoteDestino
            {
                PacoteTuristicoId = Pacote.Id,
                CidadeDestinoId = cidadeId
            });
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Pacote '{Pacote.Titulo}' cadastrado com sucesso.";
        return RedirectToPage("Index");
    }

    private async Task CarregarCidadesAsync()
    {
        CidadesDisponiveis = await _context.CidadesDestino
            .Include(c => c.PaisDestino)
            .OrderBy(c => c.PaisDestino!.Nome)
            .ThenBy(c => c.Nome)
            .ToListAsync();
    }
}
