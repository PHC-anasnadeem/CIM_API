using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblGenerateSummon")]
public partial class tblGenerateSummon
{
    [Key]
    public int PKID { get; set; }

    public string SummonIssueDate { get; set; } = null!;

    public string SummonIssedBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime SummonGeneratedDate { get; set; }

    public int? FinalID { get; set; }

    public int? FK_recID { get; set; }
}
