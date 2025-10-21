using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblMobileCurrentStatu
{
    [Key]
    public int PKID { get; set; }

    public string? UserName { get; set; }

    public int? FinalID { get; set; }

    public int? ActionType { get; set; }

    [StringLength(50)]
    public string? TypeDesc { get; set; }

    public int? SubActionType { get; set; }

    public string? CategoryType { get; set; }

    [StringLength(20)]
    public string? VisitedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransactionDate { get; set; }

    public int? UserID { get; set; }
}
