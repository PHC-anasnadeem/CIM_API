using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileCategoryLookup")]
public partial class tblMobileCategoryLookup
{
    [Key]
    public int PKID { get; set; }

    [StringLength(50)]
    public string? CategoryType { get; set; }

    public string? CategoryDesc { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public int? isDeleted { get; set; }

    public string? Definition { get; set; }

    public int? RoleID { get; set; }

    public int? StatusID { get; set; }

    public int? FK_ReportingStatus_PKID { get; set; }
}
