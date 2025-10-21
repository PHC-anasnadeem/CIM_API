using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Index("PlanID", Name = "NonClusteredIndex-20190923-095329")]
[Index("Date_Time", "ActionType", "SubActionType", "PlanID", Name = "NonClusteredIndex-20190923-095652")]
public partial class tblPhoneCalls_Web
{
    [Key]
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

    public int? RoleID { get; set; }

    public string? VisitedTime { get; set; }

    public string? LastUpdatedMode { get; set; }
}
