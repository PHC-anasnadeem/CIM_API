using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblMobileInspectionImage
{
    [Key]
    public int PKID { get; set; }

    public int FinalID { get; set; }

    public string? RegNum { get; set; }

    public string ImagePath { get; set; } = null!;

    public int? UploadedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UploadedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VisitedDate { get; set; }

    public int? isDeleted { get; set; }

    public string? Remarks { get; set; }

    public int? RoleID { get; set; }

    public string Lat { get; set; } = null!;

    public string Lng { get; set; } = null!;

    public int? FK_Hcp_recID { get; set; }
}
