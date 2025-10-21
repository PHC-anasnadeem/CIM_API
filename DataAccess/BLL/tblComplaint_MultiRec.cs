using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblComplaint_MultiRec
{
    public int recID { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? personName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ContactNum { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? PersonType { get; set; }

    public int? complaint_recID { get; set; }

    public int? Hearing_recID { get; set; }
}
