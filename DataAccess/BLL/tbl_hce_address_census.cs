using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tbl_hce_address_census
{
    [Key]
    public int PKID { get; set; }

    public int id { get; set; }

    public int? master_id { get; set; }

    public string? division { get; set; }

    public string? district { get; set; }

    public string? tehsil { get; set; }

    public string? city { get; set; }

    public string? uc { get; set; }

    public string? village_block { get; set; }

    public string? street_mohallah { get; set; }

    public string? house_shop_number { get; set; }

    public string? Address { get; set; }
}
