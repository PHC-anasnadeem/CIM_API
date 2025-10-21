using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class UploadImage
{
    public double? PKID { get; set; }

    public double? FinalID { get; set; }

    [StringLength(255)]
    public string? Image_Path { get; set; }

    [StringLength(255)]
    public string? ImageUploadMode { get; set; }

    [StringLength(255)]
    public string? Lat { get; set; }

    [StringLength(255)]
    public string? Lng { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date_Time { get; set; }

    public double? UploadedBy { get; set; }

    public double? ActionType { get; set; }

    public double? SubActionType { get; set; }

    public double? PicCount { get; set; }

    [StringLength(255)]
    public string? Council { get; set; }

    [StringLength(255)]
    public string? CouncilNo { get; set; }

    [StringLength(255)]
    public string? PHCRegistrationNo { get; set; }

    [StringLength(255)]
    public string? isFIRSubmit { get; set; }

    public bool isDeleted { get; set; }

    [StringLength(255)]
    public string? Comments { get; set; }

    [StringLength(255)]
    public string? PlanID { get; set; }

    [StringLength(255)]
    public string? VisitedDate { get; set; }
}
