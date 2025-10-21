using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblJobApplicantExperience")]
public partial class tblJobApplicantExperience
{
    [Key]
    public int recID { get; set; }

    public int jobApplication_recID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? fromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? toDate { get; set; }

    [StringLength(60)]
    public string? location { get; set; }

    [StringLength(150)]
    public string? employer { get; set; }

    [StringLength(100)]
    public string? designation { get; set; }

    public double? GrossMonthlySalary { get; set; }

    [StringLength(250)]
    public string? jobLeavingReason { get; set; }

    [StringLength(1000)]
    public string? jobResponsibilites { get; set; }

    [StringLength(50)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    public bool? isCurrently_Employed { get; set; }
}
