using System;
using System.Collections.Generic;

namespace SaatKatalog_DbFirst.Models;

public partial class Markalar
{
    public int MarkaId { get; set; }

    public string MarkaAdi { get; set; } = null!;

    public string KokenUlke { get; set; } = null!;

    public virtual ICollection<Modeller> Modellers { get; set; } = new List<Modeller>();
}
