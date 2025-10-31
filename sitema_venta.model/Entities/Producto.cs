using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.Model.Entities;

[Table("producto")]
public partial class Producto
{
    [Key]
    [Column("idproducto")]
    public int Idproducto { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string? Nombre { get; set; }

    [Column("idcategoria")]
    public int? Idcategoria { get; set; }

    [Column("stock")]
    public int? Stock { get; set; }

    [Column("precio")]
    [Precision(10, 2)]
    public decimal? Precio { get; set; }

    [Column("esactivo")]
    public bool? Esactivo { get; set; }

    [Column("fecharegistro", TypeName = "timestamp without time zone")]
    public DateTime? Fecharegistro { get; set; }

    [InverseProperty("IdproductoNavigation")]
    public virtual ICollection<Detalleventa> Detalleventa { get; set; } = new List<Detalleventa>();

    [ForeignKey("Idcategoria")]
    [InverseProperty("Productos")]
    public virtual Categoria? IdcategoriaNavigation { get; set; }
}
