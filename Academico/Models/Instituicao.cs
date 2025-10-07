using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Instituicao
    {
        public long InstituicaoID { get; set; }

        [Required(ErrorMessage = "O nome da Instituição é obrigatório!")]
        [DisplayName("Nome da Instituição")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O telefone é obrigatório!")]
        [RegularExpression(@"^\(\d{2}\) \d{5}-\d{4}$", ErrorMessage = "O telefone deve estar no formato (99) 99999-9999")]
        [DisplayName("Telefone")]
        public string Telefone { get; set; }
    }
}