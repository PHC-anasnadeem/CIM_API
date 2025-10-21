using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetCensusUpDateData
{
    public string? hcsp_sodowo;
    public string? councils;
    public double? lat;
    public double? lng;

    public int? final_id { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string uu_db_id { get; set; } = null!;

    public string? Name { get; set; }

    public string? Address { get; set; }

    public bool? is_reg_council { get; set; }

    [StringLength(50)]
    public string? council { get; set; }

    [StringLength(50)]
    public string? CouncilNo { get; set; }

    [StringLength(10)]
    public string? is_reg_with_phc { get; set; }

    [Column(TypeName = "decimal(18, 12)")]
    public decimal? Lat { get; set; }

    [Column(TypeName = "decimal(18, 12)")]
    public decimal? Lng { get; set; }

    [StringLength(50)]
    public string? ContactNo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string CensusPhcID { get; set; } = null!;

    [StringLength(10)]
    public string? CensusRegNum { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string PWDID { get; set; } = null!;

    [StringLength(50)]
    public string? PHCRegistrationNo { get; set; }

    public bool? PHCRegistrationStatus { get; set; }

    public int ID_PK { get; set; }

    [StringLength(50)]
    public string? HCE_Cat_Type { get; set; }

    public int total_beds { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string division { get; set; } = null!;

    [StringLength(50)]
    public string? District { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tehsil { get; set; } = null!;

    [StringLength(50)]
    public string? Sector_Type { get; set; }

    public string? HCSP_Name { get; set; }

    [StringLength(50)]
    public string? HCSP_SO { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string gender { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string designation { get; set; } = null!;

    [StringLength(50)]
    public string? CNICNo { get; set; }

    [StringLength(50)]
    public string? MobileNo { get; set; }

    [StringLength(50)]
    public string? HCE_Type { get; set; }

    public string? RemarksByPHCSurveyor { get; set; }

    public int? CategoryFromLookup { get; set; }

    public int? SubCategoryFromLookup { get; set; }

    public int? InsertedBy { get; set; }

    public int RecordLockedForUpdate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string CategoryDesc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string SubCategoryDesc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string TypeDesc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string LastVisitedStatus { get; set; } = null!;

    public int? ActionTakenFromLookup { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ActionDesc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string RegType { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string Distance { get; set; } = null!;

    public int VisitStatus { get; set; }

    public int isFIRSubmit { get; set; }

    public int ActionType { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Action { get; set; } = null!;

    public int SubActionType { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string SubAction { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string QuackCategory { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string QuackCategoryOther { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? VisitedDate { get; set; }

    [StringLength(50)]
    public string UploadedName { get; set; } = null!;

    public int ID { get; set; }

    public double? UserLat { get; set; }

    public double? UserLng { get; set; }

    public int? CorrectLoc { get; set; }

    public int? CurrentLoc { get; set; }

    public double? DistanceDiff { get; set; }

    public int? MarkForSurveillanceCount { get; set; }
    public string? LastVisitedBy { get; set; }
}
