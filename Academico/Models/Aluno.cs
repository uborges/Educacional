using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Aluno
    {
        public int AlunoID { get; set; }

        [Required(ErrorMessage = "O nome do Aluno é obrigatório!")]
        [DisplayName("Nome do Aluno")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório!")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "O e-mail deve estar em um formato válido")]
        [DisplayName("E-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "O CEP é obrigatório!")]
        [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "O CEP deve estar no formato 99999-999")]
        [DisplayName("CEP")]
        public string Cep { get; set; }
    }
}
