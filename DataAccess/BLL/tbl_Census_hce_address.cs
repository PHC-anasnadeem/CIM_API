using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tbl_Census_hce_address
{
    public int id { get; set; }

    public int? master_id { get; set; }

    [StringLength(255)]
    public string? division { get; set; }

    [StringLength(255)]
    public string? district { get; set; }

    [StringLength(255)]
    public string? tehsil { get; set; }

    [StringLength(255)]
    public string? city { get; set; }

    [StringLength(255)]
    public string? uc { get; set; }

    public int? is_village_or_block { get; set; }

    [StringLength(500)]
    public string? village_block { get; set; }

    public int? is_street_or_mohallah { get; set; }

    [StringLength(500)]
    public string? street_mohallah { get; set; }

    public int? is_house_or_shop { get; set; }

    [StringLength(500)]
    public string? house_shop_number { get; set; }
}
