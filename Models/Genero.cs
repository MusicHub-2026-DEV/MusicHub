using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Genero
{
    public int IdGenero { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();
}
