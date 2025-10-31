using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.Model.Entities;

[Table("menurol")]
public partial class Menurol
{
    [Key]
    [Column("idmenurol")]
    public int Idmenurol { get; set; }

    [Column("idmenu")]
    public int? Idmenu { get; set; }

    [Column("idrol")]
    public int? Idrol { get; set; }

    [ForeignKey("Idmenu")]
    [InverseProperty("Menurols")]
    public virtual Menu? IdmenuNavigation { get; set; }

    [ForeignKey("Idrol")]
    [InverseProperty("Menurols")]
    public virtual Rol? IdrolNavigation { get; set; }
}
