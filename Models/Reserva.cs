using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class Reserva
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O cliente é obrigatório.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    [Required(ErrorMessage = "O pacote turístico é obrigatório.")]
    [Display(Name = "Pacote Turístico")]
    public int PacoteTuristicoId { get; set; }

    public PacoteTuristico? PacoteTuristico { get; set; }

    [Display(Name = "Data da Reserva")]
    public DateTime DataReserva { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "O número de participantes é obrigatório.")]
    [Range(1, 500, ErrorMessage = "O número de participantes deve ser entre 1 e 500.")]
    [Display(Name = "Nº de Participantes")]
    public int NumeroParticipantes { get; set; } = 1;
}
