using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblCallRecord_Transaction
{
    [Key]
    public int recID { get; set; }

    public int? callRecord_recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? call_Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Transaction_Date { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? TransactionBy { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Comments { get; set; }
}
