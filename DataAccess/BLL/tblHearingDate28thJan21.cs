using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblHearingDate28thJan21
{
    public int Complaint_recID { get; set; }

    public DateOnly? HearingDate { get; set; }

    [StringLength(50)]
    public string? caseWorker { get; set; }
}
