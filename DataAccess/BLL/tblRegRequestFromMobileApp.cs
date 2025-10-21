using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblRegRequestFromMobileApp")]
public partial class tblRegRequestFromMobileApp
{
    [Key]
    public int ID { get; set; }

    public string orgName { get; set; } = null!;

    public string dataType { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string PersonName { get; set; } = null!;

    public string Designation { get; set; } = null!;

    public string CNIC { get; set; } = null!;

    public string MobileNumber { get; set; } = null!;
}
