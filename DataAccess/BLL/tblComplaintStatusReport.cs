using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblComplaintStatusReport")]
public partial class tblComplaintStatusReport
{
    [Unicode(false)]
    public string? ComplaintStatus { get; set; }

    public int? StatusCount { get; set; }

    [Key]
    public int ID { get; set; }
}
