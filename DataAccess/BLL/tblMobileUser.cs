using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblMobileUser
{
    [Key]
    public int PKID { get; set; }

    [StringLength(50)]
    public string UserName { get; set; } = null!;

    [StringLength(50)]
    public string LoginID { get; set; } = null!;

    [StringLength(50)]
    public string UserPassword { get; set; } = null!;

    [StringLength(50)]
    public string Department { get; set; } = null!;

    [StringLength(50)]
    public string Designation { get; set; } = null!;

    [StringLength(50)]
    public string ContactNo { get; set; } = null!;

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdateDate { get; set; }

    public bool? isEdit { get; set; }

    public bool? isState { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastLoginDate { get; set; }

    [StringLength(50)]
    public string? LoginFrom { get; set; }

    public bool? isActive { get; set; }

    public bool? isMobile { get; set; }

    public bool? isWeb { get; set; }

    public int? FK_tblUserOrganizationType_PKID { get; set; }

    public int? LAPUserID { get; set; }

    public bool? isDeleted { get; set; }

    public bool? isReadOnly { get; set; }
}
