using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblTraineeType")]
public partial class tblTraineeType
{
    [Key]
    public int TraineeTypeID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TraineeTypeName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string TraineeTypeDescription { get; set; } = null!;

    public int isDeleted { get; set; }
}
