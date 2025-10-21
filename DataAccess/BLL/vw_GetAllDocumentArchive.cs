using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllDocumentArchive
{
    public int NewsDocArchiveMasterID { get; set; }

    public int NewsCatID { get; set; }

    public int NewsSubCatID { get; set; }

    public string NewsDocArchiveTitle { get; set; } = null!;

    public string? NewsDocArchiveDesc { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(150)]
    public string NewsCatDesc { get; set; } = null!;

    public bool? CatIsDeleted { get; set; }

    [StringLength(150)]
    public string NewsSubCatDesc { get; set; } = null!;

    public bool? SubCatIsDeleted { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NewsDocDate { get; set; }
}
