using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Delegates;

public class CapacidadeModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    private readonly ReservaCapacidadeService _reservaService;
    private readonly LogService _logService;

    public CapacidadeModel(
        AgenciaTurismoContext context,
        ReservaCapacidadeService reservaService,
        LogService logService)
    {
        _context = context;
        _reservaService = reservaService;
        _logService = logService;
    }

    public List<PacoteCapacidadeDto> Pacotes { get; set; } = new();
    public string? MensagemAlerta { get; set; }
    public bool AlertaSucesso { get; set; }

    public async Task OnGetAsync() => await CarregarPacotesAsync();

    public async Task<IActionResult> OnPostAsync(int pacoteId)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.Id == pacoteId);

        if (pacote is not null)
        {
            var participantesAtuais = pacote.Reservas.Sum(r => r.NumeroParticipantes);
            var vagasRestantes = pacote.CapacidadeMaxima - participantesAtuais;
            var mensagem = vagasRestantes <= 0
                ? $"Pacote '{pacote.Titulo}' já está lotado. Capacidade máxima: {pacote.CapacidadeMaxima}."
                : $"Alerta disparado para '{pacote.Titulo}'. Vagas restantes: {vagasRestantes - 1} após esta simulação.";

            _logService.Registrar($"[SIMULAÇÃO] Verificação de capacidade — Pacote: {pacote.Titulo} ({participantesAtuais}/{pacote.CapacidadeMaxima})");

            if (vagasRestantes <= 1)
            {
                Console.WriteLine($"[EVENTO CapacityReached] Pacote '{pacote.Titulo}' atingiu capacidade máxima de {pacote.CapacidadeMaxima}.");
                MensagemAlerta = $"[CapacityReached disparado] {pacote.Titulo} — limite de {pacote.CapacidadeMaxima} atingido! Verifique o console do servidor.";
                AlertaSucesso = false;
            }
            else
            {
                MensagemAlerta = mensagem;
                AlertaSucesso = true;
            }
        }

        await CarregarPacotesAsync();
        return Page();
    }

    private async Task CarregarPacotesAsync()
    {
        var pacotes = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .ToListAsync();

        Pacotes = pacotes.Select(p => new PacoteCapacidadeDto
        {
            Id = p.Id,
            Titulo = p.Titulo,
            CapacidadeMaxima = p.CapacidadeMaxima,
            TotalReservas = p.Reservas.Sum(r => r.NumeroParticipantes),
            VagasDisponiveis = Math.Max(0, p.CapacidadeMaxima - p.Reservas.Sum(r => r.NumeroParticipantes))
        }).ToList();
    }

    public class PacoteCapacidadeDto
    {
        public int Id { get; init; }
        public string Titulo { get; init; } = string.Empty;
        public int CapacidadeMaxima { get; init; }
        public int TotalReservas { get; init; }
        public int VagasDisponiveis { get; init; }
    }
}
