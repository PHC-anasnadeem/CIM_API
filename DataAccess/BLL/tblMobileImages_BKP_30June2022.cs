using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblMobileImages_BKP_30June2022
{
    public int PKID { get; set; }

    public int FinalID { get; set; }

    public string ImagePath { get; set; } = null!;

    public int? UploadedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UploadedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VisitedDate { get; set; }

    public int? isDeleted { get; set; }

    public string? Remarks { get; set; }

    public int? RoleID { get; set; }

    public string? LastUpdatedMode { get; set; }
}
