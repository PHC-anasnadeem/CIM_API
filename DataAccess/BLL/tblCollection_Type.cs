using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblCollection_Type
{
    [Key]
    public int Collection_TypeID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Collection_Title { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Collection_Desc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Account_Code { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DueDate { get; set; }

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

    [StringLength(20)]
    public string? DueDate_Days { get; set; }

    [InverseProperty("Collection_Type")]
    public virtual ICollection<tblPayment_Detail> tblPayment_Detail { get; set; } = new List<tblPayment_Detail>();
}
