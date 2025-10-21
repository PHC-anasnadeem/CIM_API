using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblComplaint_finalDecision
{
    [Key]
    public int decision_recID { get; set; }

    public int? complaint_recID { get; set; }

    [StringLength(50)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(50)]
    public string? presentedBoard_date1 { get; set; }

    [StringLength(50)]
    public string? presentedBoard_date2 { get; set; }

    [StringLength(50)]
    public string? presentedBoard_date3 { get; set; }

    [StringLength(50)]
    public string? presentedBoard_date4 { get; set; }

    [StringLength(50)]
    public string? presentedBoard_date5 { get; set; }

    [StringLength(50)]
    public string? decisionDate { get; set; }

    public string? boardFinalDecision { get; set; }

    [StringLength(250)]
    public string? decisionType { get; set; }

    [StringLength(500)]
    public string? referralTo { get; set; }

    public int? refNursingCouncil_numNurse { get; set; }

    public int? refPMDC_numDoctor { get; set; }

    public int? refHomeopathyCouncil_numHDdoctor { get; set; }

    public int? refHD_numDoctor { get; set; }

    public int? refHD_numParamedical { get; set; }

    public int? refPolice_numDoctor { get; set; }

    public int? refPolice_numParamedical { get; set; }

    public int? refPolice_numQuack { get; set; }

    public int? refLocalAdmin_numQuack { get; set; }

    [StringLength(100)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(100)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    public int? refOther_numOther { get; set; }

    [StringLength(50)]
    public string? CommunicationDate { get; set; }

    [StringLength(250)]
    public string? Compliance_Sought_from { get; set; }
}
