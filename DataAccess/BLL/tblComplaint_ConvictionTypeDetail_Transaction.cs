using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblComplaint_ConvictionTypeDetail_Transaction
{
    [Key]
    public int ConvictionTypeDetail_TransID { get; set; }

    public int FK_ConvictionTypeDetailID { get; set; }

    public int FK_ConvictionType_Designated_ID { get; set; }

    public int FK_Decision_ID { get; set; }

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

    public int FK_complaint_recID { get; set; }

    public int FK_ConvictionType_ID { get; set; }

    public int? Designated_Count { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaint_type { get; set; }
}
