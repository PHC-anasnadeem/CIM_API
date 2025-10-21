using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblJobs_New
{
    public int recID { get; set; }

    [StringLength(250)]
    public string? positionTitle { get; set; }

    [StringLength(150)]
    public string? department { get; set; }

    [StringLength(50)]
    public string? jobLevel { get; set; }

    [StringLength(50)]
    public string? JobType { get; set; }

    [StringLength(150)]
    public string? reportsTo { get; set; }

    [StringLength(150)]
    public string? directorate { get; set; }

    [StringLength(150)]
    public string? location { get; set; }

    public string? jobResponsibilities { get; set; }

    public string? qulification { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? openDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? closeDate { get; set; }

    public bool? isActiveOnWeb { get; set; }

    [StringLength(50)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }
}
