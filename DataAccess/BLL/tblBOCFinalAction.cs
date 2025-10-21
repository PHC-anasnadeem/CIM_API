using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBOCFinalAction")]
public partial class tblBOCFinalAction
{
    [Key]
    public long FinalActionID { get; set; }

    [StringLength(50)]
    public string FinalActionName { get; set; } = null!;

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    [InverseProperty("FinalAction")]
    public virtual ICollection<tblBOCDecisionFinalAction> tblBOCDecisionFinalActions { get; set; } = new List<tblBOCDecisionFinalAction>();
}
