using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    private readonly ReservaCapacidadeService _reservaService;

    public CreateModel(AgenciaTurismoContext context, ReservaCapacidadeService reservaService)
    {
        _context = context;
        _reservaService = reservaService;
    }

    [BindProperty]
    public Reserva Reserva { get; set; } = new() { DataReserva = DateTime.Today };

    public SelectList ClientesSelectList { get; set; } = null!;
    public SelectList PacotesSelectList { get; set; } = null!;
    public PacoteTuristico? PacoteInfo { get; set; }
    public string? MensagemErro { get; set; }

    public async Task<IActionResult> OnGetAsync(int? pacoteId = null)
    {
        await CarregarSelectListsAsync();

        if (pacoteId.HasValue)
        {
            Reserva.PacoteTuristicoId = pacoteId.Value;
            PacoteInfo = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(p => p.Id == pacoteId.Value);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarSelectListsAsync();
            return Page();
        }

        var (sucesso, mensagem) = await _reservaService.CriarReservaAsync(Reserva);

        if (!sucesso)
        {
            MensagemErro = mensagem;
            await CarregarSelectListsAsync();
            return Page();
        }

        TempData["Sucesso"] = mensagem;
        return RedirectToPage("Index");
    }

    private async Task CarregarSelectListsAsync()
    {
        var clientes = await _context.Clientes
            .OrderBy(c => c.Nome)
            .ToListAsync();

        var pacotesDisponiveis = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .Where(p => p.DataInicio > DateTime.Now)
            .OrderBy(p => p.DataInicio)
            .ToListAsync();

        ClientesSelectList = new SelectList(
            clientes.Select(c => new { c.Id, Nome = $"{c.Nome} ({c.Email})" }),
            "Id", "Nome");

        PacotesSelectList = new SelectList(
            pacotesDisponiveis.Select(p => new
            {
                p.Id,
                Titulo = $"{p.Titulo} — {p.DataInicio:dd/MM/yyyy} ({p.CapacidadeMaxima - p.Reservas.Sum(r => r.NumeroParticipantes)} vagas)"
            }),
            "Id", "Titulo");
    }
}
