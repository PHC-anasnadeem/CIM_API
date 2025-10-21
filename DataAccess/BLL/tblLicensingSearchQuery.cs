using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblLicensingSearchQuery")]
public partial class tblLicensingSearchQuery
{
    public int recID { get; set; }

    [StringLength(150)]
    public string? QueryText { get; set; }

    public string? QueryValue { get; set; }
}
