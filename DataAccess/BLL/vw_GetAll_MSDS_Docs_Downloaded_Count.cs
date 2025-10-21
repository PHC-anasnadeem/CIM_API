using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAll_MSDS_Docs_Downloaded_Count
{
    public int? FK_MSDS_ID { get; set; }

    [Column("Sr.#")]
    public int? Sr__ { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string MSDS_Cat_Type { get; set; } = null!;

    [StringLength(250)]
    public string? MSDS_Title { get; set; }

    public int? Total_Docs_Downloaded { get; set; }
}
