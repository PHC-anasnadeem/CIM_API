using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblComplaint_Nature_of_Harm_Done_Detail_Transaction
{
    [Key]
    public int nature_of_harm_done_detail_TransID { get; set; }

    public int FK_nature_of_harm_done_detail_ID { get; set; }

    public int FK_nature_of_harm_done_ID { get; set; }

    public int FK_complaint_recID { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? nature_of_harm_done_other_detail { get; set; }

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
