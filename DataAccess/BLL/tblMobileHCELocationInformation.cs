using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileHCELocationInformation")]
public partial class tblMobileHCELocationInformation
{
    [Key]
    public int PKID { get; set; }

    [StringLength(50)]
    public string? PhcRegistrationNumber { get; set; }

    [StringLength(50)]
    public string? Lat { get; set; }

    [StringLength(50)]
    public string? Lng { get; set; }

    public int? VisitedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VisitedDate { get; set; }

    [StringLength(50)]
    public string? VisitedTime { get; set; }

    [StringLength(50)]
    public string? Mode { get; set; }

    public int? RoleID { get; set; }

    public int? HCEBasicInfoRecID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? FK_Hcp_recID { get; set; }

    public int? isCurrentLoc { get; set; }

    public string? UserLat { get; set; }

    public string? UserLng { get; set; }
}
