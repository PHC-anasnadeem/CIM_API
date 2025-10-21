using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileDataUploadMode")]
public partial class tblMobileDataUploadMode
{
    [Key]
    public int PKID { get; set; }

    [StringLength(50)]
    public string DataUploadMode { get; set; } = null!;

    public int? isDeleted { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsetedDate { get; set; }

    public int? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }
}
