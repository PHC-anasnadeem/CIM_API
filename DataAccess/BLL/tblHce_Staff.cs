using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblHce_Staff
{
    public int hceStaff_recID { get; set; }

    public int hce_recID { get; set; }

    public int? hceFullTimeStaff { get; set; }

    public int? hcePartTimeStaff { get; set; }

    public int? hceTotalStaff { get; set; }

    public int? FT_BoardMembership { get; set; }

    public int? PT_BoardMembership { get; set; }

    public int? FT_Management { get; set; }

    public int? PT_Management { get; set; }

    public int? FT_Medical_Surgical { get; set; }

    public int? PT_Medical_Surgical { get; set; }

    public int? FT_Consultant { get; set; }

    public int? PT_Consultant { get; set; }

    public int? FT_MedicalOfficer { get; set; }

    public int? PT_MedicalOfficer { get; set; }

    public int? FT_HouseOfficer { get; set; }

    public int? PT_HouseOfficer { get; set; }

    public int? FT_Nursing { get; set; }

    public int? PT_Nursing { get; set; }

    public int? FT_PG_Student_Resident { get; set; }

    public int? PT_PG_Student_Resident { get; set; }

    public int? FT_SupportServices { get; set; }

    public int? PT_SupportServices { get; set; }

    public int? FT_AlliedHealth { get; set; }

    public int? PT_AlliedHealth { get; set; }

    public int? FT_LHV { get; set; }

    public int? PT_LHV { get; set; }

    public int? FT_Technicians { get; set; }

    public int? PT_Technicians { get; set; }

    public int? FT_Midwives { get; set; }

    public int? PT_Midwives { get; set; }

    public int? FT_assPhysiotherapy { get; set; }

    public int? PT_assPhysiotherapy { get; set; }

    public int? FT_labTechnicians { get; set; }

    public int? PT_labTechnicians { get; set; }

    public int? FT_healthAide { get; set; }

    public int? PT_healthAide { get; set; }

    public int? FT_Receptionist { get; set; }

    public int? PT_Receptionist { get; set; }

    public int? FT_Pharmacy { get; set; }

    public int? PT_Pharmacy { get; set; }

    public int? FT_Physiotherapist { get; set; }

    public int? PT_Physiotherapist { get; set; }

    public int? FT_speechTherapist { get; set; }

    public int? PT_speechTherapist { get; set; }

    public int? FT_occcupationalTherapist { get; set; }

    public int? PT_occcupationalTherapist { get; set; }

    public int? FT_volunteers { get; set; }

    public int? PT_volunteers { get; set; }

    public int? FT_Other { get; set; }

    public int? PT_Other { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }
}
