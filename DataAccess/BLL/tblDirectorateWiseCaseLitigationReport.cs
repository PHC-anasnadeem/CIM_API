using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblDirectorateWiseCaseLitigationReport")]
public partial class tblDirectorateWiseCaseLitigationReport
{
    [Key]
    public int ID { get; set; }

    public int? DirectorateID { get; set; }

    public string? DirectorateName { get; set; }

    public int CaseCount { get; set; }
}
