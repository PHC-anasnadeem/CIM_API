using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblCounselWiseCaseLitigationReport")]
public partial class tblCounselWiseCaseLitigationReport
{
    [Key]
    public int ID { get; set; }

    public int? CounselID { get; set; }

    public string? CouncilorName { get; set; }

    public int CaseCount { get; set; }
}
