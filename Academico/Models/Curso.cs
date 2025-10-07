using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Curso
    {
        public int CursoID { get; set; }

        [Required(ErrorMessage = "O nome do Curso é obrigatório!")]
        [DisplayName("Nome do Curso")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A descrição do Curso é obrigatória!")]
        [DisplayName("Descrição")]
        public string Descricao { get; set; }

        [Required(ErrorMessage = "A carga horária é obrigatória!")]
        [DisplayName("Carga Horária")]
        [Range(1, 9999, ErrorMessage = "A carga horária deve ser entre 1 e 9999 horas")]
        public int CargaHoraria { get; set; }

        [DisplayName("Departamento")]
        public Departamento? Departamento { get; set; }

        [Required(ErrorMessage = "O Departamento é obrigatório!")]
        [DisplayName("Departamento")]
        public int DepartamentoID { get; set; }
    }
}
