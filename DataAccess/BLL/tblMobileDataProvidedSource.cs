using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileDataProvidedSource")]
[Index("DistrictID", "RoleID", "PlanStatus", Name = "IX_tblMobileDataProvidedSource")]
public partial class tblMobileDataProvidedSource
{
    [Key]
    public int PKID { get; set; }

    public int? DataProvidedBy { get; set; }

    public string? DataTitle { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ProvidedDate { get; set; }

    [StringLength(50)]
    public string? Mode { get; set; }

    public string? PlanCode { get; set; }

    public bool? PlanStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PlanStartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PlanEndDate { get; set; }

    public int? DistrictID { get; set; }

    public bool? isDeleted { get; set; }

    public int? TotalDays { get; set; }

    public string? TeamNo { get; set; }

    public int? SEQNO { get; set; }

    public int? RoleID { get; set; }

    public int? TehsilID { get; set; }

    public string? Comments { get; set; }

    public int? isInternal_External { get; set; }
}
