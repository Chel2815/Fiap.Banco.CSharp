using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace Fiap.Banco.API.Models
{
    public class Banco
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idBanco { get; set; }
        public string nomeBanco { get; set; }
        public DateTime dtCriacao { get; set; }
        public string CEP { get; set; }

    }
}
