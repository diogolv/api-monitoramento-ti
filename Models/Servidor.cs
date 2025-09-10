// Models/Servidor.cs
using System.ComponentModel.DataAnnotations;

namespace MonitoramentoTiAPI.Models
{
    public class Servidor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100)]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O endereço IP é obrigatório.")]
        [StringLength(15)]
        public string? EnderecoIP { get; set; }

        [StringLength(50)]
        public string? SistemaOperacional { get; set; }

        [StringLength(100)]
        public string? Funcao { get; set; }

        [StringLength(20)]
        public string? Status { get; set; } = "Offline"; // Valor padrão
    }
}