using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblStageWiseCaseLitigationReport")]
public partial class tblStageWiseCaseLitigationReport
{
    [Key]
    public int ID { get; set; }

    public int? StageID { get; set; }

    public string? StageName { get; set; }

    public int CaseCount { get; set; }
}
