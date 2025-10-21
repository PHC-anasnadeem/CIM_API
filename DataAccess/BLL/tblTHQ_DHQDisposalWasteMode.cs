using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQDisposalWasteMode
{
    [Key]
    public long THQ_DHQDisposalWasteModeID { get; set; }

    public string THQ_DHQDisposalWasteModeDesc { get; set; } = null!;

    [InverseProperty("THQ_DHQDisposalWasteMode")]
    public virtual ICollection<tblTHQ_DHQInfo_DisposalWasteMode> tblTHQ_DHQInfo_DisposalWasteMode { get; set; } = new List<tblTHQ_DHQInfo_DisposalWasteMode>();
}
