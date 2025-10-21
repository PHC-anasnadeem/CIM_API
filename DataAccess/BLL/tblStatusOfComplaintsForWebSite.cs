using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblStatusOfComplaintsForWebSite")]
public partial class tblStatusOfComplaintsForWebSite
{
    [Key]
    public long PKID { get; set; }

    public long FKStatusComplaintID { get; set; }

    public bool? isDeleted { get; set; }
}
