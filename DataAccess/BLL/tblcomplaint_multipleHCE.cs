using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblcomplaint_multipleHCE
{
    public int recID { get; set; }

    public int? complaint_ID { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? hceName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? hcspName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? District { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? contactNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaintType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_RegNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_RegDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlDate { get; set; }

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

    public bool? isDeleted { get; set; }

    public int? hce_recID { get; set; }
}
