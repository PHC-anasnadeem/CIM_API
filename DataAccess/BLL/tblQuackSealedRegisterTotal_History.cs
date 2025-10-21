using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblQuackSealedRegisterTotal_History
{
    public int? recID { get; set; }

    public int? totalDeSealed_onMerit { get; set; }

    public int? totalDeSealed_withConviction { get; set; }

    public double? totalFine_Imposed { get; set; }

    public double? totalFine_Collected { get; set; }
}
