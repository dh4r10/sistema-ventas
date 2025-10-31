using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.Model.Entities;

[Table("detalleventa")]
public partial class Detalleventa
{
    [Key]
    [Column("iddetalleventa")]
    public int Iddetalleventa { get; set; }

    [Column("idventa")]
    public int? Idventa { get; set; }

    [Column("idproducto")]
    public int? Idproducto { get; set; }

    [Column("cantidad")]
    public int? Cantidad { get; set; }

    [Column("precio")]
    [Precision(10, 2)]
    public decimal? Precio { get; set; }

    [Column("total")]
    [Precision(10, 2)]
    public decimal? Total { get; set; }

    [ForeignKey("Idproducto")]
    [InverseProperty("Detalleventa")]
    public virtual Producto? IdproductoNavigation { get; set; }

    [ForeignKey("Idventa")]
    [InverseProperty("Detalleventa")]
    public virtual Venta? IdventaNavigation { get; set; }
}
