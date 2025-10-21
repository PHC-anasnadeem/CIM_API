using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHcsp_TrainingDetail
{
    [Key]
    public int TrainingDetailID { get; set; }

    public int TrainingID { get; set; }

    public string TraineeName { get; set; } = null!;

    public string? Designation { get; set; }

    public string? Speciality { get; set; }

    public string? ContactNo { get; set; }

    public string? CNIC { get; set; }

    public string? NCH { get; set; }

    public string? Email { get; set; }

    public string? Qualification { get; set; }

    [Column(TypeName = "decimal(18, 1)")]
    public decimal? Experience { get; set; }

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

    public bool? isDeleted { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }

    public int? FKTraineeTypeID { get; set; }

    public int? FKHCSPCouncilTypeID { get; set; }

    public int? PreTestScore { get; set; }

    public int? PostTestScore { get; set; }

    public bool? isTrainingMaterialProvided { get; set; }

    public int? TraineeTADA { get; set; }

    [StringLength(50)]
    public string? TraineeType_Other { get; set; }

    public int? Entry_Verified { get; set; }

    public bool? isActive { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DataFixationBy { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DataFixationComment { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataFixationDate { get; set; }
}
