using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileHCEImagesUpload")]
[Index("PlanID", Name = "IX_tblMobileHCEImagesUpload")]
[Index("ActionType", "SubActionType", Name = "IX_tblMobileHCEImagesUpload_1")]
[Index("FinalID", Name = "NonClusteredIndex-20180507-101500")]
[Index("RoleID", Name = "NonClusteredIndex-20181025-104455")]
public partial class tblMobileHCEImagesUpload
{
    [Key]
    public int PKID { get; set; }

    public int FinalID { get; set; }

    public string Image_Path { get; set; } = null!;

    [StringLength(50)]
    public string ImageUploadMode { get; set; } = null!;

    public string Lat { get; set; } = null!;

    public string Lng { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date_Time { get; set; }

    public int UploadedBy { get; set; }

    public int? ActionType { get; set; }

    public int? SubActionType { get; set; }

    public int? PicCount { get; set; }

    [StringLength(50)]
    public string? Council { get; set; }

    [StringLength(50)]
    public string? CouncilNo { get; set; }

    public string? PHCRegistrationNo { get; set; }

    public int? isFIRSubmit { get; set; }

    public bool? isDeleted { get; set; }

    public string? Comments { get; set; }

    public int? PlanID { get; set; }

    public string? VisitedDate { get; set; }

    public int? RequestedBy { get; set; }

    public string? SpecialRemarks { get; set; }

    public int? RoleID { get; set; }

    public string? VisitedTime { get; set; }

    public string? LastUpdatedMode { get; set; }

    [StringLength(50)]
    public string? PracticingType { get; set; }
}
