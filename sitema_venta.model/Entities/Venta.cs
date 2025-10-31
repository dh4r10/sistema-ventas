using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.Model.Entities;

[Table("venta")]
public partial class Venta
{
    [Key]
    [Column("idventa")]
    public int Idventa { get; set; }

    [Column("numerodocumento")]
    [StringLength(40)]
    public string? Numerodocumento { get; set; }

    [Column("tipopago")]
    [StringLength(50)]
    public string? Tipopago { get; set; }

    [Column("total")]
    [Precision(10, 2)]
    public decimal? Total { get; set; }

    [Column("fecharegistro", TypeName = "timestamp without time zone")]
    public DateTime? Fecharegistro { get; set; }

    [InverseProperty("IdventaNavigation")]
    public virtual ICollection<Detalleventa> Detalleventa { get; set; } = new List<Detalleventa>();
}
