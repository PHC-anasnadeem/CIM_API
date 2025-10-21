using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblCaseWorkerReport")]
public partial class tblCaseWorkerReport
{
    [Unicode(false)]
    public string? Caseworker_Name { get; set; }

    public int? CasesCount { get; set; }

    [Key]
    public int ID { get; set; }
}
