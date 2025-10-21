using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblTrainingCategory")]
public partial class tblTrainingCategory
{
    [Key]
    public int PKTrainingCategoryID { get; set; }

    [StringLength(50)]
    public string TrainingCategoryName { get; set; } = null!;
}
