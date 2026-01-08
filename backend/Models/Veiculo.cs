using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Estacionamento_Trabalho1_TADS.Models
{
    public class Veiculo
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Modelo { get; set; }
        public string? AnoDeFabricacao { get; set; }
        public int IdDFabricante { get; set; }
        public int Quilometragem { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(IdDFabricante))]
        public Fabricante? Fabricante { get; set; }
        public ICollection<Aluguel>? Alugueis { get; set; }

    }
}
