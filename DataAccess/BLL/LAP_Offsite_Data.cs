using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Offsite_Data
{
    public int hce_recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PHCProvisionalLicenseNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HceType { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? HceName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? City { get; set; }

    public int? BedCapacity { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Telephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Services { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }
}
