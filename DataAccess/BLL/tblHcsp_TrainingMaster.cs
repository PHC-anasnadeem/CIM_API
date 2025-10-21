using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHcsp_TrainingMaster
{
    [Key]
    public int TrainingID { get; set; }

    public int Hcp_recID { get; set; }

    [StringLength(50)]
    public string? PhcRegistrationNo { get; set; }

    [StringLength(50)]
    public string TrainingNo { get; set; } = null!;

    [StringLength(50)]
    public string TrainingType { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    public string Venue { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string Facilitators { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string InsertedBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public int? TrainingTypeID { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataFixationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DataFixationBy { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DataFixationComment { get; set; }

    public bool? isActive { get; set; }

    public int? Batch_Training_Type { get; set; }

    public int? Batch_Training_Sub_Type { get; set; }
}
