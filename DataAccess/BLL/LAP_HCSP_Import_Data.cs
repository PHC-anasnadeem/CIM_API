using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_HCSP_Import_Data
{
    public int Hcp_recID { get; set; }

    public int? recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCRegistrationNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPDesignation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSP_Status { get; set; }

    [StringLength(9)]
    [Unicode(false)]
    public string HCSPStatus { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPQualification { get; set; }

    public string? HCSPRegistrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationType { get; set; }

    public string? HCSP_registrationType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSP_CNIC { get; set; }

    public string? HCSPMailingAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPTown { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPCity { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? HCSPDivision { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? District_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPDistrict { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPTelephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPFax { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? HCSPEmail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public bool? is_HCSP_Currently_Working { get; set; }
}
