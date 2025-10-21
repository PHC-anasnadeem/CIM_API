using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblPhcRegistration_Machinery_Transaction
{
    [Key]
    public long MachineryID_Trans { get; set; }

    public int RegistrationID { get; set; }

    [StringLength(150)]
    public string? Department { get; set; }

    public long? Reg_MachineryID { get; set; }

    public long? MachineryID { get; set; }

    public int? Number { get; set; }

    public int? Functional { get; set; }

    public int? NonFunctional { get; set; }

    [StringLength(500)]
    public string? MakeModel { get; set; }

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
