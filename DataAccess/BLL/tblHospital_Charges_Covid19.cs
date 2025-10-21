using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblHospital_Charges_Covid19
{
    public int Rec_ID { get; set; }

    [StringLength(250)]
    public string HCE_Name { get; set; } = null!;

    [StringLength(50)]
    public string? Reg_Num { get; set; }

    public int? FK_District_ID { get; set; }

    [StringLength(50)]
    public string? Sector_Type { get; set; }

    [StringLength(350)]
    public string? File_Name { get; set; }

    public bool Is_Active { get; set; }

    public int? Inserted_BY { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Inserted_Date { get; set; }

    [StringLength(250)]
    public string? HCE_Name_Before_Update { get; set; }
}
