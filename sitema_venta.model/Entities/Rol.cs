using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.Model.Entities;

[Table("rol")]
public partial class Rol
{
    [Key]
    [Column("idrol")]
    public int Idrol { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string? Nombre { get; set; }

    [Column("fecharegistro", TypeName = "timestamp without time zone")]
    public DateTime? Fecharegistro { get; set; }

    [InverseProperty("IdrolNavigation")]
    public virtual ICollection<Menurol> Menurols { get; set; } = new List<Menurol>();

    [InverseProperty("IdrolNavigation")]
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
