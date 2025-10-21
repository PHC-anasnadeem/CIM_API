using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBHUDisposalWasteMode")]
public partial class tblBHUDisposalWasteMode
{
    [Key]
    public long BHUDisposalWasteModeID { get; set; }

    public string BHUDisposalWasteModeDesc { get; set; } = null!;
}
