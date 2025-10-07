using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Departamento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do Departamento é obrigatório!")]
        [DisplayName("Nome do Departamento")]
        public string Nome { get; set; }

        [DisplayName("Instituição")]
        public Instituicao? Instituicao { get; set; }

        [Required(ErrorMessage = "A Instituição é obrigatória!")]
        [DisplayName("Instituição")]
        public long InstituicaoID { get; set; }
    }
}
