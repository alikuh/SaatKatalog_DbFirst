using System;
using System.Collections.Generic;

namespace SaatKatalog_DbFirst.Models;

public partial class Modeller
{
    public int ModelId { get; set; }

    public string ModelAdi { get; set; } = null!;

    public string Mekanizma { get; set; } = null!;

    public string KasaTipi { get; set; } = null!;

    public decimal Fiyat { get; set; }

    public int MarkaFkId { get; set; }

    public virtual Markalar MarkaFk { get; set; } = null!;
}
