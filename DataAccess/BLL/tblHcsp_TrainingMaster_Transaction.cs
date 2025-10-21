using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHcsp_TrainingMaster_Transaction
{
    [Key]
    public int Transaction_TrainingID { get; set; }

    public int TrainingID { get; set; }

    public int Hcp_recID { get; set; }

    [StringLength(50)]
    public string PhcRegistrationNo { get; set; } = null!;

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
}
