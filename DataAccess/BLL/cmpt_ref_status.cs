using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class cmpt_ref_status
{
    [Key]
    public int PKID { get; set; }

    public string Orignal_DB_Status { get; set; } = null!;

    public string? COO_Upper_Dashboard_Status { get; set; }

    public string? COO_Lower_Dashboard_Status { get; set; }
}
