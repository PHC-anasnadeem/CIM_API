using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblCosting_Pricing_PrivateHCE
{
    [Key]
    public int PKID { get; set; }

    public string Name { get; set; } = null!;

    public string Hospital_ClinicName { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public string CNIC { get; set; } = null!;

    public string Email { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }
}
