using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblPHCPaymentBank")]
public partial class tblPHCPaymentBank
{
    [Key]
    public int PK_ID { get; set; }

    [StringLength(50)]
    public string? BankName { get; set; }

    public string? BankAccount { get; set; }

    public bool? isActive { get; set; }
}
