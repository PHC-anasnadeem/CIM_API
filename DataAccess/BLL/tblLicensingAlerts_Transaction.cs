using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblLicensingAlerts_Transaction
{
    [Key]
    public int recID { get; set; }

    public int? FKLicenseAlert_recID { get; set; }

    public int? HCSP_registerID { get; set; }

    [StringLength(150)]
    public string? letterSentDate { get; set; }

    public bool? isLetterSent { get; set; }

    public int? dayAlert { get; set; }

    public bool? isAlert { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public bool? isResponseReceived { get; set; }

    public bool? isDeRegistered { get; set; }

    public string? comments { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? alertDueDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? responseReceivedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeRegisteredDate { get; set; }

    [StringLength(500)]
    public string? noticeReason { get; set; }

    public string? actionTakenDetail { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? actionTakenDate { get; set; }
}
