using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQMedicalEquipment
{
    [Key]
    public long THQ_DHQMedicalEquipmentID { get; set; }

    public string THQ_DHQMedicalEquipmentDesc { get; set; } = null!;

    [InverseProperty("THQ_DHQMedicalEquipment")]
    public virtual ICollection<tbTHQ_DHQInfo_MedicalEquipment> tbTHQ_DHQInfo_MedicalEquipment { get; set; } = new List<tbTHQ_DHQInfo_MedicalEquipment>();
}
