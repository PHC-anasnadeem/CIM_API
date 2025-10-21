using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblTrainingType")]
public partial class tblTrainingType
{
    [Key]
    public int TrainingTypeID { get; set; }

    [StringLength(50)]
    public string TrainingTypeDesc { get; set; } = null!;

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ImsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }
}
