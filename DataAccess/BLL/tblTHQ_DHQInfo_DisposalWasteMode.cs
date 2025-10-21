using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQInfo_DisposalWasteMode
{
    [Key]
    public long ID { get; set; }

    public long THQ_DHQInfoID { get; set; }

    public long THQ_DHQDisposalWasteModeID { get; set; }

    public bool? Yes_No { get; set; }

    public string? Remarks { get; set; }

    [ForeignKey("THQ_DHQDisposalWasteModeID")]
    [InverseProperty("tblTHQ_DHQInfo_DisposalWasteMode")]
    public virtual tblTHQ_DHQDisposalWasteMode THQ_DHQDisposalWasteMode { get; set; } = null!;

    [ForeignKey("THQ_DHQInfoID")]
    [InverseProperty("tblTHQ_DHQInfo_DisposalWasteMode")]
    public virtual tblTHQ_DHQInformation THQ_DHQInfo { get; set; } = null!;
}
