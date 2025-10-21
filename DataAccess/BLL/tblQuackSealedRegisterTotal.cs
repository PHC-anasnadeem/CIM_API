using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblQuackSealedRegisterTotal")]
public partial class tblQuackSealedRegisterTotal
{
    public int? recID { get; set; }

    public int? totalDeSealed_onMerit { get; set; }

    public int? totalDeSealed_withConviction { get; set; }

    public double? totalFine_Imposed { get; set; }

    public double? totalFine_Collected { get; set; }
}
