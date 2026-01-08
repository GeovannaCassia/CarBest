using System.ComponentModel.DataAnnotations;

namespace Estacionamento_Trabalho1_TADS.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(11), Required]
        public string? CPF { get; set; }
        [Required]
        public string? NomeCompleto { get; set; }
        [Required]
        public string? Email { get; set; }
        public string? Telefone { get; set; }

        public ICollection<Aluguel>? Alugueis { get; set; }

    }
}
