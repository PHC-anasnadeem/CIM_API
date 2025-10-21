using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileSubCategoryLookup")]
public partial class tblMobileSubCategoryLookup
{
    [Key]
    public int PKID { get; set; }

    public int FK_MobileCategoryLookup_PKID { get; set; }

    [StringLength(50)]
    public string? SubCategoryDesc { get; set; }

    public int? isDeleted { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }
}
