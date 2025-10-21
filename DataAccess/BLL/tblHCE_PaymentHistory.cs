using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCE_PaymentHistory
{
    [Key]
    public int hcePaymentID { get; set; }

    public int? hce_recID { get; set; }

    [StringLength(50)]
    public string? hceID { get; set; }

    [StringLength(50)]
    public string? paymentType { get; set; }

    [StringLength(50)]
    public string? paymentNumber { get; set; }

    [StringLength(50)]
    public string? Amount { get; set; }

    [StringLength(50)]
    public string? payment_Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? payment_date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? nextPayment_DueDate { get; set; }

    [StringLength(500)]
    public string? comments { get; set; }

    [StringLength(50)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }
}
