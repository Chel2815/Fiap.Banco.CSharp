using System.ComponentModel.DataAnnotations;

namespace Fiap.Banco.API.Models
{
    public class Agencia
    {
        [Key]
        public int idAgencia { get; set; }

        public string nmEndereco { get; set; }

        public string cep { get; set; }

    }
}
