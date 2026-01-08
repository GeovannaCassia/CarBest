using System.ComponentModel.DataAnnotations;

namespace Estacionamento_Trabalho1_TADS.Models
{
    public class Funcionario
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(11), Required]
        public string? CPF { get; set; }
        [Required]
        public string? Nome { get; set; }
        [Required]
        public string? Cargo { get; set; }
        [Required]
        public string? EmailCorporativo { get; set; }

        public ICollection<Aluguel>? Alugueis { get; set; }
    }
}
