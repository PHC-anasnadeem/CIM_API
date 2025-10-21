using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tbTHQ_DHQInfo_NonMedicalEquipment
{
    [Key]
    public long ID { get; set; }

    public long THQ_DHQInfoID { get; set; }

    public long THQ_DHQNonMedicalEquipmentID { get; set; }

    public bool Available { get; set; }

    public int AvailableNos { get; set; }

    public int Functional { get; set; }

    public int Repairable { get; set; }

    public int UnServiceable { get; set; }

    public string? Remarks { get; set; }

    [ForeignKey("THQ_DHQInfoID")]
    [InverseProperty("tbTHQ_DHQInfo_NonMedicalEquipment")]
    public virtual tblTHQ_DHQInformation THQ_DHQInfo { get; set; } = null!;

    [ForeignKey("THQ_DHQNonMedicalEquipmentID")]
    [InverseProperty("tbTHQ_DHQInfo_NonMedicalEquipment")]
    public virtual tblTHQ_DHQNonMedicalEquipment THQ_DHQNonMedicalEquipment { get; set; } = null!;
}
