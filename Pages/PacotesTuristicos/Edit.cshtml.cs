using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public EditModel(AgenciaTurismoContext context) => _context = context;

    [BindProperty]
    public PacoteTuristico Pacote { get; set; } = new();

    [BindProperty]
    public int[] CidadeIds { get; set; } = Array.Empty<int>();

    public List<CidadeDestino> CidadesDisponiveis { get; set; } = new();
    public List<int> CidadeIdsSelecionados { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.PacoteDestinos)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pacote is null)
            return NotFound();

        Pacote = pacote;
        CidadeIdsSelecionados = pacote.PacoteDestinos.Select(pd => pd.CidadeDestinoId).ToList();
        await CarregarCidadesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarCidadesAsync();
            CidadeIdsSelecionados = CidadeIds.ToList();
            return Page();
        }

        var pacote = await _context.PacotesTuristicos
            .Include(p => p.PacoteDestinos)
            .FirstOrDefaultAsync(p => p.Id == Pacote.Id);

        if (pacote is null)
            return NotFound();

        pacote.Titulo = Pacote.Titulo;
        pacote.Descricao = Pacote.Descricao;
        pacote.DataInicio = Pacote.DataInicio;
        pacote.Preco = Pacote.Preco;
        pacote.CapacidadeMaxima = Pacote.CapacidadeMaxima;

        _context.PacoteDestinos.RemoveRange(pacote.PacoteDestinos);

        foreach (var cidadeId in CidadeIds)
        {
            _context.PacoteDestinos.Add(new PacoteDestino
            {
                PacoteTuristicoId = pacote.Id,
                CidadeDestinoId = cidadeId
            });
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Pacote '{pacote.Titulo}' atualizado com sucesso.";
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
