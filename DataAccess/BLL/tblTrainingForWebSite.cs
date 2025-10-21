using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblTrainingForWebSite")]
public partial class tblTrainingForWebSite
{
    [Key]
    public long ID { get; set; }

    public string? ExternalPlanID { get; set; }

    public string? AccountNum { get; set; }

    public string? PHCPHCRegistrationNumber { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? trainername { get; set; }
}
