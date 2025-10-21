using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQNonMedicalEquipment
{
    [Key]
    public long THQ_DHQNonMedicalEquipmentID { get; set; }

    public string THQ_DHQNonMedicalEquipmentDesc { get; set; } = null!;

    [InverseProperty("THQ_DHQNonMedicalEquipment")]
    public virtual ICollection<tbTHQ_DHQInfo_NonMedicalEquipment> tbTHQ_DHQInfo_NonMedicalEquipment { get; set; } = new List<tbTHQ_DHQInfo_NonMedicalEquipment>();
}
