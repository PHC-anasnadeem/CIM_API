using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblJobApplication")]
public partial class tblJobApplication
{
    public int recID { get; set; }

    [StringLength(50)]
    public string? ApplicantNumber { get; set; }

    [StringLength(150)]
    public string? postApplied { get; set; }

    public int? job_RecID { get; set; }

    [StringLength(50)]
    public string? jobAX_recID { get; set; }

    [StringLength(150)]
    public string? Department { get; set; }

    [StringLength(50)]
    public string? firstName { get; set; }

    [StringLength(50)]
    public string? middleName { get; set; }

    [StringLength(50)]
    public string? lastName { get; set; }

    [StringLength(150)]
    public string? fatherName { get; set; }

    [StringLength(100)]
    public string? birthPlace { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? birthDate { get; set; }

    [StringLength(50)]
    public string? maritalStatus { get; set; }

    [StringLength(50)]
    public string? religion { get; set; }

    [StringLength(50)]
    public string? nationality { get; set; }

    [StringLength(255)]
    public string? email { get; set; }

    [StringLength(50)]
    public string? domicile { get; set; }

    [StringLength(50)]
    public string? NIC { get; set; }

    [StringLength(250)]
    public string? presentAddress { get; set; }

    [StringLength(250)]
    public string? permanentAddress { get; set; }

    [StringLength(255)]
    public string? presentPTCL { get; set; }

    [StringLength(50)]
    public string? mobile { get; set; }

    [StringLength(50)]
    public string? permanentPTCL { get; set; }

    [StringLength(100)]
    public string? Reference1_Name { get; set; }

    [StringLength(250)]
    public string? Reference1_Address { get; set; }

    [StringLength(250)]
    public string? Reference1_ContactNumber { get; set; }

    [StringLength(255)]
    public string? Reference1_Email { get; set; }

    [StringLength(50)]
    public string? Reference1_Relationship { get; set; }

    [StringLength(100)]
    public string? Reference2_Name { get; set; }

    [StringLength(250)]
    public string? Reference2_Address1 { get; set; }

    [StringLength(250)]
    public string? Reference2_ContactNumber1 { get; set; }

    [StringLength(255)]
    public string? Reference2_Email1 { get; set; }

    [StringLength(50)]
    public string? Reference2_Relationship1 { get; set; }

    [StringLength(150)]
    public string? PHCRelatives_Name { get; set; }

    [StringLength(100)]
    public string? PHCRelatives_Designation { get; set; }

    [StringLength(50)]
    public string? PHCRelatives_Relationship { get; set; }

    [StringLength(1000)]
    public string? duties_RecentJob { get; set; }

    public bool? physicalDisability { get; set; }

    public bool? mental_illness { get; set; }

    public bool? tubercluosis { get; set; }

    public bool? crimeOrOffence { get; set; }

    public bool? majorOperation { get; set; }

    public bool? declaration { get; set; }

    [StringLength(255)]
    public string? signaturePath { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dateOfSubmission { get; set; }

    [StringLength(50)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? interviewDate { get; set; }

    [StringLength(50)]
    public string? interviewTime { get; set; }

    public bool? isAvailable { get; set; }

    [StringLength(50)]
    public string? applicationStatus { get; set; }

    [StringLength(1000)]
    public string? comments { get; set; }

    public bool? is_E_recruitment { get; set; }

    [StringLength(150)]
    public string? PHCRelatives_Name2 { get; set; }

    [StringLength(100)]
    public string? PHCRelatives_Designation2 { get; set; }

    [StringLength(50)]
    public string? PHCRelatives_Relationship2 { get; set; }

    public bool? is_integrated { get; set; }

    [StringLength(255)]
    public string? CVAttachement { get; set; }

    [StringLength(250)]
    public string? NOCAttachement { get; set; }

    public bool? Is_Ever_Worked_Govt_SemiGovt { get; set; }

    public bool? Is_Govt_Employee { get; set; }

    public bool? Is_Pak_Army_Forces { get; set; }

    [StringLength(50)]
    public string? totalAge { get; set; }

    [StringLength(50)]
    public string? totalExperience { get; set; }

    [StringLength(50)]
    public string? International_Contact { get; set; }

    [StringLength(50)]
    public string? totalExperience_Govt { get; set; }

    [StringLength(50)]
    public string? Gender { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? challanAttachment { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Applied_Location { get; set; }

    public bool? Is_External { get; set; }

    public int? Current_Basic_Salary { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Benefits_List { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? PicAttachement { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date_Of_Joining { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date_Of_Last_Promotion { get; set; }
}
