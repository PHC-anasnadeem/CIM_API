using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCE_Management
{
    [Key]
    public int hceManagement_recID { get; set; }

    public int hce_recID { get; set; }

    [StringLength(50)]
    public string? ceo_Title { get; set; }

    [StringLength(50)]
    public string? ceo_FirstName { get; set; }

    [StringLength(50)]
    public string? ceo_LastName { get; set; }

    [StringLength(50)]
    public string? ceo_Sex { get; set; }

    [StringLength(50)]
    public string? ceo_CurrentStatus { get; set; }

    [StringLength(50)]
    public string? ceo_isCeoInchargeOfotherOrg { get; set; }

    [StringLength(50)]
    public string? ceo_Qulification { get; set; }

    [StringLength(50)]
    public string? ceo_2ndOrgName { get; set; }

    [StringLength(50)]
    public string? ceo_2ndOrgCity { get; set; }

    [StringLength(50)]
    public string? ceo_Email { get; set; }

    [StringLength(50)]
    public string? ceo_Telephone { get; set; }

    [StringLength(50)]
    public string? ceo_Mobile { get; set; }

    [StringLength(50)]
    public string? ceo_BeginDate { get; set; }

    [StringLength(50)]
    public string? inAbsence_inchargeName { get; set; }

    [StringLength(50)]
    public string? inAbsence_title { get; set; }

    [StringLength(50)]
    public string? inAbsence_inchargeFname { get; set; }

    [StringLength(50)]
    public string? inAbsence_inchargeLname { get; set; }

    [StringLength(50)]
    public string? inAbsence_inchargeTelephone { get; set; }

    [StringLength(50)]
    public string? inAbsence_inchargeFax { get; set; }

    [StringLength(50)]
    public string? inAbsence_inchargeQualification { get; set; }

    [StringLength(50)]
    public string? MedicalDir_Title { get; set; }

    [StringLength(50)]
    public string? MedicalDir_FirstName { get; set; }

    [StringLength(50)]
    public string? MedicalDir_LastName { get; set; }

    [StringLength(50)]
    public string? MedicalDir_Sex { get; set; }

    [StringLength(50)]
    public string? MedicalDir_Telephone { get; set; }

    [StringLength(50)]
    public string? MedicalDir_Fax { get; set; }

    [StringLength(50)]
    public string? MedicalDir_Email { get; set; }

    [StringLength(50)]
    public string? MedicalDir_Qualification { get; set; }

    [StringLength(50)]
    public string? MedicalDir_Status { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MedicalDir_isInchargeofOtherOrg { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MedicalDir_OtherOrgName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MedicalDir_OtherOrgAddress { get; set; }

    [StringLength(50)]
    public string? NursingDir_Title { get; set; }

    [StringLength(50)]
    public string? NursingDir_FirstName { get; set; }

    [StringLength(50)]
    public string? NursingDir_LastName { get; set; }

    [StringLength(50)]
    public string? NursingDir_Qualification { get; set; }

    [StringLength(50)]
    public string? NursingDir_BeginDate { get; set; }

    [StringLength(50)]
    public string? NursingDir_Email { get; set; }

    [StringLength(50)]
    public string? NursingDir_Telephone { get; set; }

    [StringLength(50)]
    public string? NursingDir_Mobile { get; set; }

    [StringLength(50)]
    public string? pharmacyIncharge_Title { get; set; }

    [StringLength(50)]
    public string? pharmacyIncharge_FirstName { get; set; }

    [StringLength(50)]
    public string? pharmacyIncharge_LastName { get; set; }

    [StringLength(50)]
    public string? pharmacyIncharge_Qualification { get; set; }

    [StringLength(50)]
    public string? pharmacyIncharge_BeginDate { get; set; }

    [StringLength(50)]
    public string? pharmacyIncharge_Telephone { get; set; }

    [StringLength(50)]
    public string? pharmacyIncharge_Mobile { get; set; }

    [StringLength(50)]
    public string? pharmacyIncharge_Email { get; set; }

    [StringLength(50)]
    public string? labIncharge_Title { get; set; }

    [StringLength(50)]
    public string? labIncharge_FirstName { get; set; }

    [StringLength(50)]
    public string? labIncharge_LastName { get; set; }

    [StringLength(50)]
    public string? labIncharge_Qualification { get; set; }

    [StringLength(50)]
    public string? labIncharge_BeginDate { get; set; }

    [StringLength(50)]
    public string? labIncharge_Telephone { get; set; }

    [StringLength(50)]
    public string? labIncharge_Mobile { get; set; }

    [StringLength(50)]
    public string? labIncharge_Email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [StringLength(50)]
    public string? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ceo_Designation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? inAbsence_Designation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MedicalDir_Designation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MedicalDir_BeginDate { get; set; }

    [StringLength(50)]
    public string? MedicalDir_Mobile { get; set; }
}
