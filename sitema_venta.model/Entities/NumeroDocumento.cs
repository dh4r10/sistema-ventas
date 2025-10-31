using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.Model.Entities;

[Table("numerodocumento")]
public partial class Numerodocumento
{
    [Key]
    [Column("idnumerodocumento")]
    public int Idnumerodocumento { get; set; }

    [Column("ultimo_numero")]
    public int UltimoNumero { get; set; }

    [Column("fecharegistro", TypeName = "timestamp without time zone")]
    public DateTime? Fecharegistro { get; set; }
}
