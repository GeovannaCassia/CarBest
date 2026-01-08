using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estacionamento_Trabalho1_TADS.Models
{
    public class Aluguel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int IdCliente { get; set; }
        [Required]
        public int IdVeiculo {  get; set; }
        [Required]
        public int IdFuncionario { get; set; }
        public DateTime DataDeRetirada { get; set; }
        public DateTime? DataDeDevolucao { get; set; }
        public int KMInicial { get; set; }
        public int KMFinal { get; set; }
        public double CustoDiario { get; set; }
        public double CustoTotal { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(IdCliente))]
        public Cliente? Cliente { get; set; }

        [ForeignKey(nameof(IdVeiculo))]
        public Veiculo? Veiculo { get; set; }

        [ForeignKey(nameof(IdFuncionario))]
        public Funcionario? Funcionario { get; set; }
    }
}
