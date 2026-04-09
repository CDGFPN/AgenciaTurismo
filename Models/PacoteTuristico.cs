using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class PacoteTuristico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    [Display(Name = "Data de Início")]
    public DateTime DataInicio { get; set; }

    [Required(ErrorMessage = "A capacidade máxima é obrigatória.")]
    [Range(1, 10000, ErrorMessage = "A capacidade deve ser entre 1 e 10000.")]
    [Display(Name = "Capacidade Máxima")]
    public int CapacidadeMaxima { get; set; }

    [Required(ErrorMessage = "O preço é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    [Display(Name = "Preço (R$)")]
    public decimal Preco { get; set; }

    [Display(Name = "Excluído")]
    public bool IsDeleted { get; set; }

    [Display(Name = "Data de Exclusão")]
    public DateTime? DeletedAt { get; set; }

    public List<PacoteDestino> PacoteDestinos { get; set; } = new();
    public List<Reserva> Reservas { get; set; } = new();
}
