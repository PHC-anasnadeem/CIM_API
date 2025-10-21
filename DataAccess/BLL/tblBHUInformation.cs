using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBHUInformation")]
public partial class tblBHUInformation
{
    [Key]
    public long BHUInfoID { get; set; }

    [StringLength(50)]
    public string BHUFacilityCode { get; set; } = null!;

    public string BHUName { get; set; } = null!;

    [StringLength(50)]
    public string BHUManageBy { get; set; } = null!;

    public long DistrictID { get; set; }

    public long TehsilID { get; set; }

    public string? UCName { get; set; }

    public string? Mauza_Village { get; set; }

    public string BHUInchargeName { get; set; } = null!;

    [StringLength(50)]
    public string Designation { get; set; } = null!;

    [StringLength(50)]
    public string? MobileNo { get; set; }

    [StringLength(50)]
    public string? PhoneNo { get; set; }

    public int? Hcp_RecID { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    public DateOnly? EditedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SurveyDate { get; set; }

    public string? Comments { get; set; }
}
