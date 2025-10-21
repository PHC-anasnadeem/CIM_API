using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblCourtWiseCaseLitigationReport")]
public partial class tblCourtWiseCaseLitigationReport
{
    [Key]
    public int ID { get; set; }

    public int? CourtID { get; set; }

    public string? CourtName { get; set; }

    public int CaseCount { get; set; }
}
