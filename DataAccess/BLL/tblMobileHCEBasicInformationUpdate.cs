using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileHCEBasicInformationUpdate")]
public partial class tblMobileHCEBasicInformationUpdate
{
    [Key]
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

    public int? VisitedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VisitedDate { get; set; }

    public string? VisitedTime { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationNumber { get; set; }

    public int? FinalId { get; set; }

    public int? RoleID { get; set; }

    [StringLength(50)]
    public string? Mode { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? FK_Hcp_recID { get; set; }

    public string? UserLat { get; set; }

    public string? UserLng { get; set; }

    public bool is_Active { get; set; }
}
