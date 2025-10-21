using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetCensusAllData_BKP_16MAY2025
{
    public int? final_id { get; set; }

    public int uu_db_id { get; set; }

    [StringLength(255)]
    public string? Name { get; set; }

    [StringLength(1000)]
    public string? Address { get; set; }

    public int? is_reg_council { get; set; }

    [StringLength(25)]
    public string? councils { get; set; }

    [StringLength(255)]
    public string? CouncilNo { get; set; }

    public int? is_reg_with_phc { get; set; }

    public double? lat { get; set; }

    public double? lng { get; set; }

    [StringLength(15)]
    public string? ContactNo { get; set; }

    [StringLength(255)]
    public string? CensusPhcID { get; set; }

    [StringLength(255)]
    public string? CensusRegNum { get; set; }

    public int? PWDID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhcLicenseType { get; set; }

    public int ID_PK { get; set; }

    [StringLength(25)]
    public string? HCE_Cat_Type { get; set; }

    public int? total_beds { get; set; }

    [StringLength(50)]
    public string? division { get; set; }

    [StringLength(50)]
    public string? district { get; set; }

    [StringLength(50)]
    public string? tehsil { get; set; }

    [StringLength(50)]
    public string? sector_type { get; set; }

    [StringLength(255)]
    public string? hcsp_name { get; set; }

    [StringLength(255)]
    public string? hcsp_sodowo { get; set; }

    public int? gender { get; set; }

    [StringLength(255)]
    public string? designation { get; set; }

    [StringLength(15)]
    public string? hcsp_cnic { get; set; }

    [StringLength(15)]
    public string? hce_mobile { get; set; }

    [StringLength(15)]
    public string? ptct { get; set; }

    [StringLength(9)]
    [Unicode(false)]
    public string HCE_Type { get; set; } = null!;

    public string? RemarksByPHCSurveyor { get; set; }

    public int? CategoryFromLookup { get; set; }

    public int? SubCategoryFromLookup { get; set; }

    [StringLength(50)]
    public string? LastVisitedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastVisitedDate { get; set; }

    public bool? RecordLockedForUpdate { get; set; }

    public string? CategoryDesc { get; set; }

    [StringLength(50)]
    public string? SubCategoryDesc { get; set; }

    public string? TypeDesc { get; set; }

    public string? LastVisitedStatus { get; set; }

    public int? ActionTakenFromLookup { get; set; }

    public string? ActionDesc { get; set; }

    [StringLength(23)]
    [Unicode(false)]
    public string RegType { get; set; } = null!;

    [Column(TypeName = "numeric(1, 1)")]
    public decimal Distance { get; set; }

    public int VisitStatus { get; set; }

    public int isFIRSubmit { get; set; }

    public int? ActionType { get; set; }

    public string? Action { get; set; }

    public int? SubActionType { get; set; }

    public string? SubAction { get; set; }

    public string? QuackCategory { get; set; }

    public string? QuackCategoryOther { get; set; }

    public string? Town_Name_June2018 { get; set; }

    public string? New_UC_June2018 { get; set; }

    public double? UserLat { get; set; }

    public double? UserLng { get; set; }

    public string? UC_CODE_June2018 { get; set; }

    public string? RegMapStatus { get; set; }

    public int? RoleID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastUpdatedDate { get; set; }

    [StringLength(50)]
    public string? LastUpdatedBy { get; set; }

    [StringLength(15)]
    public string? hce_ptcl { get; set; }

    [Precision(6)]
    public DateTime? QuackInsertedDate { get; set; }

    [StringLength(200)]
    public string? Source { get; set; }
}
