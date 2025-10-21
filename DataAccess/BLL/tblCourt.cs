using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblCourt")]
public partial class tblCourt
{
    [Key]
    public int ID { get; set; }

    [StringLength(50)]
    public string CourtName { get; set; } = null!;

    public int InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    public int? OrderBy { get; set; }

    public int? CourtGroup { get; set; }
}
