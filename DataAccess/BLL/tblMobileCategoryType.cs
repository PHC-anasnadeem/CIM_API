using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileCategoryType")]
public partial class tblMobileCategoryType
{
    [Key]
    public int PKID { get; set; }

    public string? TypeDesc { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public int? isDeleted { get; set; }

    public string? Definition { get; set; }

    public int? FIRAssociated { get; set; }

    public int? RoleID { get; set; }

    public int? StatusID { get; set; }

    public int Status { get; set; }
}
