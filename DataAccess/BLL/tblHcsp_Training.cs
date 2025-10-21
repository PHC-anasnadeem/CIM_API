using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHcsp_Training
{
    [Key]
    public long TrainingID { get; set; }

    public int Hcp_recID { get; set; }

    [StringLength(50)]
    public string PhcRegistrationNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? TrainingDate { get; set; }

    [Unicode(false)]
    public string? Trainers { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertDate { get; set; }

    public string? Name { get; set; }

    public string? Contact_Number { get; set; }

    public string? NCH_CNIC { get; set; }

    public string? EmailAddress { get; set; }

    public string? Qualification { get; set; }

    public string? Experience { get; set; }

    public string? Venue { get; set; }

    public string? Designation { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TrainingEndDate { get; set; }

    [Unicode(false)]
    public string? TrainingNo { get; set; }
}
