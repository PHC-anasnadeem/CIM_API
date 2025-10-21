using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblSpeciality")]
public partial class tblSpeciality
{
    [Key]
    public int recID { get; set; }

    [StringLength(50)]
    public string? speciality { get; set; }

    [StringLength(50)]
    public string? department { get; set; }

    public int? sequenceNo { get; set; }

    public bool? isDeleted { get; set; }
}
