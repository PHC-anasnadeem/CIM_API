using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblCG_Training
{
    [Key]
    public int recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? hcspName { get; set; }

    [StringLength(250)]
    public string? Clinic { get; set; }

    [StringLength(500)]
    public string? clinicAddress { get; set; }

    [StringLength(150)]
    public string? qualification { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? sincePractiseDate { get; set; }

    [StringLength(100)]
    public string? Mobile { get; set; }

    [StringLength(100)]
    public string? Ptcl { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(50)]
    public string? CNIC { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? formFillingDate { get; set; }

    public int? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    public int? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }
}
