using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblFacilitatorData")]
public partial class tblFacilitatorData
{
    [Key]
    public int ID { get; set; }

    public string? Facilitator_Name { get; set; }

    public int? Facilitator_Training_Count { get; set; }

    public int? TrainingTypeID { get; set; }

    [StringLength(50)]
    public string? TrainingType { get; set; }
}
