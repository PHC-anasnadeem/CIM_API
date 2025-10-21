using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblStatus_Licensing
{
    [Key]
    public int recID { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? status_Admin { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? status_WebUser { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? module { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? status_Type { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? TargetTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? TotalTime_Lahore { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? TotalTime_OutLahore { get; set; }

    public int? SequenceNumber { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(150)]
    public string? statusResponsibility { get; set; }

    [StringLength(500)]
    public string? required_Data { get; set; }
}
