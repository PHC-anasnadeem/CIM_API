using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblInstrument_Type
{
    [Key]
    public int Instrument_TypeID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Instrument_Title { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Instrument_Desc { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public bool? isActive { get; set; }

    [InverseProperty("Instrument_Type")]
    public virtual ICollection<tblPayment_Detail> tblPayment_Detail { get; set; } = new List<tblPayment_Detail>();
}
