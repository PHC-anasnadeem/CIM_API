using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBOCDecisionFinalAction_Transaction
{
    [Key]
    public int BOCDescisionFinalActionID_Trans { get; set; }

    public int BOCDescisionFinalActionID { get; set; }

    public int BOCDecisionID { get; set; }

    public long FinalActionID { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DeadLine { get; set; }

    public long ReferralToID { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ActionImplemenedDate { get; set; }

    public string? Remarks { get; set; }

    public bool? isImplemented { get; set; }
}
