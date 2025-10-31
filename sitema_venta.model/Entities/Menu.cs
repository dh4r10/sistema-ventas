using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.Model.Entities;

[Table("menu")]
public partial class Menu
{
    [Key]
    [Column("idmenu")]
    public int Idmenu { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string? Nombre { get; set; }

    [Column("icono")]
    [StringLength(50)]
    public string? Icono { get; set; }

    [Column("url")]
    [StringLength(50)]
    public string? Url { get; set; }

    [InverseProperty("IdmenuNavigation")]
    public virtual ICollection<Menurol> Menurols { get; set; } = new List<Menurol>();
}
