using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBOCCouncilor")]
public partial class tblBOCCouncilor
{
    [Key]
    public int CouncilorID { get; set; }

    [StringLength(500)]
    public string CouncilorName { get; set; } = null!;

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    [InverseProperty("LitigationCouncilor")]
    public virtual ICollection<tblBOCDecision> tblBOCDecisions { get; set; } = new List<tblBOCDecision>();
}
