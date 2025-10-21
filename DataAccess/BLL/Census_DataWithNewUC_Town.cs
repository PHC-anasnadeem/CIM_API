using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class Census_DataWithNewUC_Town
{
    public int? org_db_id { get; set; }

    [StringLength(255)]
    public string? town_name { get; set; }

    [StringLength(255)]
    public string? town_id { get; set; }

    [StringLength(255)]
    public string? new_uc { get; set; }

    [StringLength(255)]
    public string? new_uc_id { get; set; }

    [StringLength(255)]
    public string? old_uc_id { get; set; }

    [StringLength(255)]
    public string? UC_Code { get; set; }
}
