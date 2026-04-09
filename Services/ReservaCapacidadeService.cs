using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Services;

public class CapacidadeAtingidaEventArgs : EventArgs
{
    public PacoteTuristico Pacote { get; }
    public int TotalReservas { get; }

    public CapacidadeAtingidaEventArgs(PacoteTuristico pacote, int totalReservas)
    {
        Pacote = pacote;
        TotalReservas = totalReservas;
    }
}

public class ReservaCapacidadeService
{
    public event EventHandler<CapacidadeAtingidaEventArgs>? CapacityReached;

    private readonly AgenciaTurismoContext _context;
    private readonly LogService _logService;

    public static readonly Func<int, int, decimal> CalcularTotalReserva =
        (numeroParticipantes, precoPorPessoa) => (decimal)(numeroParticipantes * precoPorPessoa);

    public ReservaCapacidadeService(AgenciaTurismoContext context, LogService logService)
    {
        _context = context;
        _logService = logService;
        CapacityReached += OnCapacityReached;
    }

    public async Task<(bool Sucesso, string Mensagem)> CriarReservaAsync(Reserva reserva)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.Id == reserva.PacoteTuristicoId);

        if (pacote is null)
            return (false, "Pacote turístico não encontrado.");

        if (pacote.DataInicio <= DateTime.Now)
            return (false, "Apenas pacotes com data futura podem ser reservados.");

        var participantesAtuais = pacote.Reservas.Sum(r => r.NumeroParticipantes);
        var vagasRestantes = pacote.CapacidadeMaxima - participantesAtuais;

        if (vagasRestantes <= 0)
            return (false, $"O pacote '{pacote.Titulo}' atingiu a capacidade máxima de {pacote.CapacidadeMaxima} participantes.");

        if (reserva.NumeroParticipantes > vagasRestantes)
            return (false, $"Vagas insuficientes. Restam apenas {vagasRestantes} vaga(s) neste pacote.");

        var reservaDuplicada = await _context.Reservas.AnyAsync(r =>
            r.ClienteId == reserva.ClienteId &&
            r.PacoteTuristicoId == reserva.PacoteTuristicoId &&
            r.DataReserva.Date == reserva.DataReserva.Date);

        if (reservaDuplicada)
            return (false, "O cliente já possui uma reserva para este pacote nesta data.");

        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();

        _logService.Registrar($"Reserva criada — Cliente ID {reserva.ClienteId}, Pacote: {pacote.Titulo}, Participantes: {reserva.NumeroParticipantes}");

        var totalAposReserva = participantesAtuais + reserva.NumeroParticipantes;
        if (totalAposReserva >= pacote.CapacidadeMaxima)
            CapacityReached?.Invoke(this, new CapacidadeAtingidaEventArgs(pacote, totalAposReserva));

        return (true, "Reserva criada com sucesso.");
    }

    public async Task<int> ObterVagasDisponiveisAsync(int pacoteId)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.Id == pacoteId);

        if (pacote is null) return 0;

        var participantesAtuais = pacote.Reservas.Sum(r => r.NumeroParticipantes);
        return Math.Max(0, pacote.CapacidadeMaxima - participantesAtuais);
    }

    private void OnCapacityReached(object? sender, CapacidadeAtingidaEventArgs args)
    {
        var mensagem = $"[ALERTA DE CAPACIDADE] Pacote '{args.Pacote.Titulo}' atingiu o limite de {args.Pacote.CapacidadeMaxima} participantes.";
        Console.WriteLine(mensagem);
        _logService.Registrar(mensagem);
    }
}
