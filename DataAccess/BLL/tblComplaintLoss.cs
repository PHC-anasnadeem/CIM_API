using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblComplaintLoss")]
public partial class tblComplaintLoss
{
    public int? complaint_recID { get; set; }

    [StringLength(1500)]
    [Unicode(false)]
    public string? ComplainantLoss { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantLossID { get; set; }
}
