using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBHUInfo_DisposalWasteMode
{
    [Key]
    public long ID { get; set; }

    public long BHUInfoID { get; set; }

    public long BHUDisposalWasteModeID { get; set; }

    public bool? Yes_No { get; set; }
}
