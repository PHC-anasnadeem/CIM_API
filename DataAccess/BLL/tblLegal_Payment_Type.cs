using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblLegal_Payment_Type
{
    [Key]
    public int Payment_Type_ID { get; set; }

    [StringLength(100)]
    public string Payment_Type_Desc { get; set; } = null!;
}
