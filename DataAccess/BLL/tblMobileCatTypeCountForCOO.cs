using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileCatTypeCountForCOO")]
public partial class tblMobileCatTypeCountForCOO
{
    [Key]
    public int PKID { get; set; }

    public string CategoryDesc { get; set; } = null!;

    public int TypeID { get; set; }

    public int TotalSealed { get; set; }
}
