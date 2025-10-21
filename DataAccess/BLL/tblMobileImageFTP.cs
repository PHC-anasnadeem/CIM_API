using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileImageFTP")]
public partial class tblMobileImageFTP
{
    [Key]
    public int PKID { get; set; }

    public string? FTPBaseUrl { get; set; }

    public string? FTPUser { get; set; }

    public string? FTPPass { get; set; }

    public int? isActive { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
