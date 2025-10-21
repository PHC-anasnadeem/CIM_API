using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Duplicate_Participent
{
    public long? Sr_No { get; set; }

    public int TrainingID { get; set; }

    [StringLength(50)]
    public string TrainingNo { get; set; } = null!;

    [StringLength(50)]
    public string? PhcRegistrationNo { get; set; }

    public int TrainingDetailID { get; set; }

    public string TraineeName { get; set; } = null!;

    public string? CNIC { get; set; }

    public string? ContactNo { get; set; }

    [StringLength(50)]
    public string? TrainingCategoryName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    public string Venue { get; set; } = null!;

    public string Facilitators { get; set; } = null!;

    public int? Batch_Training_Type { get; set; }

    public int? Batch_Training_Sub_Type { get; set; }

    public string? VenueName { get; set; }

    public long? row_num { get; set; }
}
