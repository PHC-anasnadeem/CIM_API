using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblRegistration_ServicesProvided_Transanction
{
    [Key]
    public long ServicesProvidedID_Trans { get; set; }

    public int RegistrationID { get; set; }

    public long? ServicesProvidedID { get; set; }

    [StringLength(150)]
    public string? Department { get; set; }

    public int? Beds { get; set; }

    public int? Doctors { get; set; }

    public int? Nurses { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }
}
