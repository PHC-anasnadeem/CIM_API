using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblHCSPTrainedCountForCOO")]
public partial class tblHCSPTrainedCountForCOO
{
    [Key]
    public int ID { get; set; }

    public int TotalTrainingCount { get; set; }

    public int TotalPublicTrainingCount { get; set; }

    public int TotalPrivateTrainingCount { get; set; }

    public int TotalCatITrainingCount { get; set; }

    public int TotalCatIITrainingCount { get; set; }

    public int TotalCatIIITrainingCount { get; set; }

    public int? TotalCatIPublicTrainingCount { get; set; }

    public int? TotalCatIPrivateTrainingCount { get; set; }

    public int? TotalCatIIPublicTrainingCount { get; set; }

    public int? TotalCatIIPrivateTrainingCount { get; set; }

    public int? TotalCatIIIPublicTrainingCount { get; set; }

    public int? TotalCatIIIPrivateTrainingCount { get; set; }
}
