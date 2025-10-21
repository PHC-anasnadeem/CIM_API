using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("TransactionLog")]
public partial class TransactionLog
{
    [Key]
    public int TransactionLog_Seq { get; set; }

    public string? SP_Name { get; set; }

    public string? LastRunStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastRunDateTime { get; set; }

    public string? RefreshBy { get; set; }

    public int? isSuccess { get; set; }
}
