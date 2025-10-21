using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblJobApplicantTraining
{
    [Key]
    public int recID { get; set; }

    public int jobApplication_recID { get; set; }

    [StringLength(200)]
    public string? training_Certification { get; set; }

    [StringLength(50)]
    public string? duration { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? fromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? toDate { get; set; }

    [StringLength(250)]
    public string? institution { get; set; }

    [StringLength(50)]
    public string? country { get; set; }

    [StringLength(50)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }
}
