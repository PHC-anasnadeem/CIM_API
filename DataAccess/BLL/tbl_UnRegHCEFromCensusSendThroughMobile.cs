using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tbl_UnRegHCEFromCensusSendThroughMobile
{
    [Key]
    public int ID { get; set; }

    public string? HCEName { get; set; }

    [StringLength(50)]
    public string? MobileNo { get; set; }

    [StringLength(50)]
    public string? CNICNo { get; set; }

    [StringLength(50)]
    public string? Lat { get; set; }

    [StringLength(50)]
    public string? Lng { get; set; }

    public string? Comments { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isSend { get; set; }

    public int? final_id { get; set; }

    [StringLength(50)]
    public string? District { get; set; }

    [StringLength(50)]
    public string? Sector_Type { get; set; }

    [StringLength(50)]
    public string? OrgType { get; set; }

    [StringLength(50)]
    public string? HCSP_Type { get; set; }

    [StringLength(50)]
    public string? HCSP_SO { get; set; }

    [StringLength(50)]
    public string? PHCRegistrationNo { get; set; }

    public bool? PHCRegistrationStatus { get; set; }

    public bool? CouncilStatus { get; set; }

    [StringLength(50)]
    public string? CouncilName { get; set; }

    [StringLength(50)]
    public string? CouncilNo { get; set; }

    [StringLength(50)]
    public string? UpdateStatus { get; set; }

    [StringLength(50)]
    public string? UpdateSubStatus { get; set; }

    public string? HCSP_Name { get; set; }

    public string? HCEAddress { get; set; }

    public string? CategoryBySurveyor { get; set; }

    public int? CategoryFromLookup { get; set; }

    public int? SubCategoryFromLookup { get; set; }

    public int? ActionTakenFromLookup { get; set; }

    public int? DataUploadMode { get; set; }

    public int? DataProvideBy { get; set; }

    public int? isDuplicate { get; set; }

    public int? DuplicateWith { get; set; }

    public bool? isNoticeIssued { get; set; }

    [StringLength(50)]
    public string? NoticeNo { get; set; }

    public string? ImagePath { get; set; }

    public int? PlanCodeID { get; set; }

    public int? UpdatedStatus { get; set; }

    public int? isFIRSubmit { get; set; }

    public int? RoleID { get; set; }

    public double? UserLat { get; set; }

    public double? UserLng { get; set; }

    public int? CorrectLoc { get; set; }

    public int? CurrentLoc { get; set; }

    public double? DistanceDiff { get; set; }

    public string? LastUpdatedMode { get; set; }

    public bool is_Active { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Start_Time { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? End_Time { get; set; }
}
