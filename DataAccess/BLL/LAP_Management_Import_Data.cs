using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Management_Import_Data
{
    [StringLength(150)]
    [Unicode(false)]
    public string? PHCProvisionalLicenseNo { get; set; }

    public int hce_recID { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string Position { get; set; } = null!;

    [StringLength(50)]
    public string? Title { get; set; }

    [StringLength(101)]
    public string? Name { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Designation { get; set; }

    [StringLength(50)]
    public string? Sex { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [StringLength(50)]
    public string? InchargeOfotherOrg { get; set; }

    [StringLength(50)]
    public string? _2ndOrgName { get; set; }

    [StringLength(50)]
    public string? _2ndOrgCity { get; set; }

    [StringLength(50)]
    public string? Qulification { get; set; }

    [StringLength(50)]
    public string? email { get; set; }

    [StringLength(50)]
    public string? Telephone { get; set; }

    [StringLength(50)]
    public string? Mobile { get; set; }

    [StringLength(50)]
    public string? FAX { get; set; }

    [StringLength(50)]
    public string? start_date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [StringLength(50)]
    public string? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }
}
