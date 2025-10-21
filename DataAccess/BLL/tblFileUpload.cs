using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblFileUpload")]
public partial class tblFileUpload
{
    [Key]
    public int iFileID { get; set; }

    public int? iRecID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FileType { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? FileName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Module { get; set; }

    [Unicode(false)]
    public string? FilePath { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dsDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }
}
