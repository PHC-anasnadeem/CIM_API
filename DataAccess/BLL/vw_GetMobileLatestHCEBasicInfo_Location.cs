using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetMobileLatestHCEBasicInfo_Location
{
    public int recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dataType { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? orgName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orgType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PersonName { get; set; }

    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MobileNumber { get; set; }

    public int? bedStrength { get; set; }

    public int? BasicInfoVisitedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BasicInfoVisitedDate { get; set; }

    public string? BasicInfoVisitedTime { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationNumber { get; set; }

    public int? FinalId { get; set; }

    public int? BasicInfoRoleID { get; set; }

    [StringLength(50)]
    public string? BasicInfoMode { get; set; }

    [StringLength(50)]
    public string? BasicInfoVisitedUserName { get; set; }

    [StringLength(50)]
    public string? Lat { get; set; }

    [StringLength(50)]
    public string? Lng { get; set; }

    public int? LoctionVisitedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LoctionVisitedDate { get; set; }

    [StringLength(50)]
    public string? LoctionVisitedTime { get; set; }

    public int? LocationRoleID { get; set; }

    [StringLength(50)]
    public string? LocationMode { get; set; }

    [StringLength(50)]
    public string? LocationVisitedUserName { get; set; }

    [StringLength(50)]
    public string? LocRegNum { get; set; }
}
