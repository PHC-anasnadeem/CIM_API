using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("ImportDataWithOutDuplicateByIshtiaq")]
public partial class ImportDataWithOutDuplicateByIshtiaq
{
    public double? FinalID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date_Time { get; set; }

    [StringLength(255)]
    public string? UploadedBy { get; set; }

    public double? ActionType { get; set; }

    public double? SubActionType { get; set; }

    [StringLength(255)]
    public string? Council { get; set; }

    [StringLength(255)]
    public string? CouncilNo { get; set; }

    [StringLength(255)]
    public string? PHCRegistrationNo { get; set; }

    [StringLength(255)]
    public string? Comments { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VisitedDate { get; set; }

    [StringLength(255)]
    public string? SpecialRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VisitedTime { get; set; }

    [StringLength(255)]
    public string? LastUpdatedMode { get; set; }

    [Column("Uploaded By")]
    public double? Uploaded_By { get; set; }

    public double? PlanCodeID { get; set; }
}
