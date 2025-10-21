using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileAppVer")]
public partial class tblMobileAppVer
{
    [Key]
    public int PKID { get; set; }

    [StringLength(50)]
    public string? MobileAppVerCode { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UploadDate { get; set; }

    [StringLength(50)]
    public string? PortNo { get; set; }

    public bool? OutDated { get; set; }

    public string? Remarks { get; set; }

    [StringLength(50)]
    public string? MobileAppVerName { get; set; }

    public string? GeneralRemarks { get; set; }
}
