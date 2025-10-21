using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Staff_Summery_Data
{
    [StringLength(150)]
    [Unicode(false)]
    public string? PHCProvisionalLicenseNo { get; set; }

    public int hceStaff_recID { get; set; }

    public int hce_recID { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string Staff_Type { get; set; } = null!;

    [StringLength(32)]
    [Unicode(false)]
    public string Staff_Category { get; set; } = null!;

    public int? FT_BoardMembership { get; set; }

    public int? PT_BoardMembership { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }
}
