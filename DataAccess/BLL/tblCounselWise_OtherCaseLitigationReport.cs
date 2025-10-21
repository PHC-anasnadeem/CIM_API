using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblCounselWise_OtherCaseLitigationReport
{
    [Key]
    public int ID { get; set; }

    public string? CouncilorName { get; set; }

    public int CaseCount { get; set; }
}
