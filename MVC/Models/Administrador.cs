using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Administrador
{
    public int IdAdmin { get; set; }

    public int IdUsuario { get; set; }

    public int NivelAcesso { get; set; }

    public DateOnly DataPromocao { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
