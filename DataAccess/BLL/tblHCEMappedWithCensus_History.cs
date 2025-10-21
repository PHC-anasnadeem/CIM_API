using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCEMappedWithCensus_History
{
    [Key]
    public int PKID { get; set; }

    public int tblHCEMappedWithCensus_ID { get; set; }

    public int FinalID { get; set; }

    public string PHCRegistrationNo { get; set; } = null!;

    public int isActive { get; set; }

    public int MappedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime MappedDate { get; set; }

    public int? ModuleID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime HistoryDate { get; set; }
}
