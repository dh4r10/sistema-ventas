using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.Model.Entities;

[Table("usuario")]
public partial class Usuario
{
    [Key]
    [Column("idusuario")]
    public int Idusuario { get; set; }

    [Column("nombrecompleto")]
    [StringLength(100)]
    public string? Nombrecompleto { get; set; }

    [Column("correo")]
    [StringLength(40)]
    public string? Correo { get; set; }

    [Column("idrol")]
    public int? Idrol { get; set; }

    [Column("clave")]
    [StringLength(40)]
    public string? Clave { get; set; }

    [Column("esactivo")]
    public bool? Esactivo { get; set; }

    [Column("fecharegistro", TypeName = "timestamp without time zone")]
    public DateTime? Fecharegistro { get; set; }

    [ForeignKey("Idrol")]
    [InverseProperty("Usuarios")]
    public virtual Rol? IdrolNavigation { get; set; }
}
