using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBOCReferralTo")]
public partial class tblBOCReferralTo
{
    [Key]
    public long ReferralToID { get; set; }

    [StringLength(50)]
    public string ReferralToIDName { get; set; } = null!;

    public long? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public long? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    [InverseProperty("ReferralTo")]
    public virtual ICollection<tblBOCDecisionFinalAction> tblBOCDecisionFinalActions { get; set; } = new List<tblBOCDecisionFinalAction>();
}
