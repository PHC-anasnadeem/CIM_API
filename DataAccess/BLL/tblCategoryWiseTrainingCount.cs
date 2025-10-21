using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblCategoryWiseTrainingCount")]
public partial class tblCategoryWiseTrainingCount
{
    [Key]
    public int ID { get; set; }

    public int TotalCount { get; set; }

    public int Cat1Count { get; set; }

    public int Cat2Count { get; set; }

    public int Cat3Count { get; set; }
}
