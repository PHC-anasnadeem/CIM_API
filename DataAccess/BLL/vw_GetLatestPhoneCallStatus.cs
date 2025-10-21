using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetLatestPhoneCallStatus
{
    public int PKID { get; set; }

    public int FinalID { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Image_Path { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ImageUploadMode { get; set; } = null!;

    [Column(TypeName = "numeric(1, 1)")]
    public decimal Lat { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal Lng { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date_Time { get; set; }

    public int UploadedBy { get; set; }

    public int? ActionType { get; set; }

    public int? SubActionType { get; set; }

    public int PicCount { get; set; }

    [StringLength(50)]
    public string? Council { get; set; }

    [StringLength(50)]
    public string? CouncilNo { get; set; }

    public string? PHCRegistrationNo { get; set; }

    public int isFIRSubmit { get; set; }

    public bool? isDeleted { get; set; }

    public string? Comments { get; set; }

    public int? PlanID { get; set; }

    public string? VisitedDate { get; set; }

    public int? RequestedBy { get; set; }

    public string? SpecialRemarks { get; set; }

    public int? RoleID { get; set; }
}
