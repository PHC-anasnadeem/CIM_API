using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetLatestVisitStatus
{
    public int PKID { get; set; }

    public int FinalID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date_Time { get; set; }

    public int UploadedBy { get; set; }

    public int? ActionType { get; set; }

    public int? SubActionType { get; set; }

    [StringLength(50)]
    public string? Council { get; set; }

    [StringLength(50)]
    public string? CouncilNo { get; set; }

    public string? PHCRegistrationNo { get; set; }

    public bool? isDeleted { get; set; }

    public string? Comments { get; set; }

    public int? PlanID { get; set; }

    public string? VisitedDate { get; set; }

    public int? RequestedBy { get; set; }

    public string? SpecialRemarks { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string UploadedMode { get; set; } = null!;

    public int? isFIRSubmit { get; set; }
}
