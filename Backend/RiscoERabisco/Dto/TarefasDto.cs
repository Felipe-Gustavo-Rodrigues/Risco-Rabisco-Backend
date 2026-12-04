using RiscoERabisco.Models;
using System.ComponentModel.DataAnnotations;

namespace RiscoERabisco.Dto
{
    public class TarefasDto
    {
        public class CreateTarefaDto
        {
            [Required]
            [StringLength(1000, MinimumLength = 1, ErrorMessage = "O texto da tarefa deve ter entre 1 e 10000 caracteres.")]
            public string TextoTarefa { get; set; } = null!;


            [Required]
            [StringLength(50, MinimumLength = 1, ErrorMessage = "O texto da tarefa deve ter entre 1 e 50 caracteres.")]
            public string Categoria { get; set; } = "Geral";
        }

        public class UpdateTarefaDto
        {

            [Required]
            [StringLength(1000, MinimumLength = 1, ErrorMessage = "O texto da tarefa deve ter entre 1 e 10000 caracteres.")]
            public string TextoTarefa { get; set; } = null!;

            [Required]
            [StringLength(50, MinimumLength = 1, ErrorMessage = "O texto da tarefa deve ter entre 1 e 50 caracteres.")]
            public string Categoria { get; set; } = "Geral";

            [Required]
            public bool StatusConclusao { get; set; }
        }

        public class UpdateStatusTarefaDto
        {
            [Required]
            public bool StatusConclusao { get; set; }
        }

        public class UpdateTextoTarefaDto
        {
            [Required]
            [StringLength(1000, MinimumLength = 1, ErrorMessage = "O texto da tarefa deve ter entre 1 e 10000 caracteres.")]
            public string TextoTarefa { get; set; } = null!;
        }

        public class UpdateCategoriaTarefaDto
        {
            [Required]
            [StringLength(50, MinimumLength = 1, ErrorMessage = "O texto da tarefa deve ter entre 1 e 50 caracteres.")]
            public string Categoria { get; set; } = "Geral";
        }
    }
}
