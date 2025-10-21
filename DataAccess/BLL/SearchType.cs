using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("SearchType")]
public partial class SearchType
{
    [Key]
    public long SearchTypeID { get; set; }

    [StringLength(50)]
    public string SearchTypeDesc { get; set; } = null!;

    [StringLength(50)]
    public string SearchTypeValue { get; set; } = null!;
}
