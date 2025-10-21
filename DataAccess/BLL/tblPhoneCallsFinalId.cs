using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblPhoneCallsFinalId")]
public partial class tblPhoneCallsFinalId
{
    public double? FinalID { get; set; }
}
