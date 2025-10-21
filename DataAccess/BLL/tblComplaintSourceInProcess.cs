using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblComplaintSourceInProcess")]
public partial class tblComplaintSourceInProcess
{
    [Unicode(false)]
    public string? ComplaintSource { get; set; }

    public int? SourceCount { get; set; }

    [Key]
    public int ID { get; set; }
}
