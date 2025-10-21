using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblComplaintSource")]
public partial class tblComplaintSource
{
    [Key]
    public long PKComplaintSourceID { get; set; }

    [StringLength(50)]
    public string ComplaintSourceDesc { get; set; } = null!;
}
