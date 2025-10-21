using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblComplaintScanDoc
{
    public int recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    public bool? Complaint { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Complaint_pg { get; set; }

    public bool? affidavit { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? affidavit_pg { get; set; }

    public bool? reply { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? reply_pg { get; set; }

    public bool? rejoinder { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? rejoinder_pg { get; set; }

    public bool? medicalRecords { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? medicalRecords_pg { get; set; }

    public bool? DeathCertificate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeathCertificate_pg { get; set; }

    public bool? Postmortem { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? postmortem_pg { get; set; }

    public bool? admissionSlip { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? admissionSlip_pg { get; set; }

    public bool? dischargeSlip { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dischargeSlip_pg { get; set; }

    public bool? receipt { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? receipt_pg { get; set; }

    public bool? hearing { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hearing_pg { get; set; }

    public bool? expertOpinion { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? expertOpinion_pg { get; set; }

    public bool? decesion { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? decesion_pg { get; set; }

    public bool? attendence { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? attendence_pg { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedDate { get; set; }
}
