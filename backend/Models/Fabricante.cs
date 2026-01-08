using System.ComponentModel.DataAnnotations;

namespace Estacionamento_Trabalho1_TADS.Models
{
    public class Fabricante
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Nome { get; set; }
        public ICollection<Veiculo>? Veiculos { get; set; }
        public string? Origem { get; set; }
        public string? AnoDeFundação { get; set; }
    }
}
