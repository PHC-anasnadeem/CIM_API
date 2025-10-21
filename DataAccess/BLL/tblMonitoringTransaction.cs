using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblMonitoringTransaction")]
public partial class tblMonitoringTransaction
{
    public int recID { get; set; }

    public int? ComplaintID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Total_Target_Days { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Status_Complaint { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Scope_Complaint { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? DelayReason { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ReqAction { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? CaseAction { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? IsDeleted { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaintType { get; set; }
}
