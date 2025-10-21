using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class db_growth_rate_detail
{
    [Key]
    public int growth_rate_detail_id { get; set; }

    public int growth_rate_id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? table_name { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? data_size_MB { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? index_size_MB { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? total_rows { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? last_modified_dte { get; set; }

    [ForeignKey("growth_rate_id")]
    [InverseProperty("db_growth_rate_detail")]
    public virtual db_growth_rate growth_rate { get; set; } = null!;
}
