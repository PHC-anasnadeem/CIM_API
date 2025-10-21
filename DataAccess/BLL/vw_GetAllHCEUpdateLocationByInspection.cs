using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllHCEUpdateLocationByInspection
{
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

    public int PKID { get; set; }
}
