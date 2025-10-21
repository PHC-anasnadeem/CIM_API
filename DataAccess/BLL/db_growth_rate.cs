using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class db_growth_rate
{
    [Key]
    public int growth_rate_id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? db_name { get; set; }

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? log_size_MB { get; set; }

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? row_size_MB { get; set; }

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? total_size_MB { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? inserted_dte { get; set; }

    [InverseProperty("growth_rate")]
    public virtual ICollection<db_growth_rate_detail> db_growth_rate_detail { get; set; } = new List<db_growth_rate_detail>();
}
