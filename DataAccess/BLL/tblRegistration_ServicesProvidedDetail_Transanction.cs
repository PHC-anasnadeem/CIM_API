using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblRegistration_ServicesProvidedDetail_Transanction
{
    [Key]
    public long ServicesProvidedDetailID_Trans { get; set; }

    public long ServicesProvidedDetailID { get; set; }

    public long ServicesProvidedID { get; set; }

    public long Reg_ServicesID { get; set; }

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
