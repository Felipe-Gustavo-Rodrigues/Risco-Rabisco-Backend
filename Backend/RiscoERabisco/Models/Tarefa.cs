using System;
using System.Collections.Generic;

namespace RiscoERabisco.Models;

public partial class Tarefa
{
    public int IdTarefa { get; set; }

    public int IdUsuario { get; set; }

    public string TextoTarefa { get; set; } = null!;

    public bool StatusConclusao { get; set; }

    public DateTime DataCriacao { get; set; }

    public string Categoria { get; set; } = "Geral";

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
