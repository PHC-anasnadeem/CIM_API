using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Index("FinalID", Name = "NonClusteredIndex-20180507-101642")]
[Index("UploadedBy", Name = "NonClusteredIndex-20180726-124232")]
[Index("FinalID", Name = "NonClusteredIndex-20180726-124250")]
public partial class tblMobileImage
{
    [Key]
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
