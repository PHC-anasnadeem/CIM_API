using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("CensusUnRegData")]
public partial class CensusUnRegData
{
    public int id { get; set; }

    public int? final_id { get; set; }

    [Precision(6)]
    public DateTime? date_time { get; set; }

    public double? lat { get; set; }

    public double? lng { get; set; }

    [StringLength(255)]
    public string? file_path { get; set; }

    public int? hce_category { get; set; }

    [StringLength(50)]
    public string? sector_type { get; set; }

    public int? hce_sub_category { get; set; }

    [StringLength(255)]
    public string? hcsp_name { get; set; }

    [StringLength(255)]
    public string? hcsp_sodowo { get; set; }

    public int? gender { get; set; }

    [StringLength(50)]
    public string? gender_status { get; set; }

    [StringLength(255)]
    public string? designation { get; set; }

    public int? gen_qualification { get; set; }

    [StringLength(25)]
    public string? general_qulification { get; set; }

    public int? pro_qualification { get; set; }

    [StringLength(25)]
    public string? professioal_qualification { get; set; }

    [StringLength(255)]
    public string? other_quali { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string pro_quali_sub_yes_no { get; set; } = null!;

    [StringLength(255)]
    public string? professioal_qualification_2 { get; set; }

    [StringLength(25)]
    public string? professioal_qualification_3 { get; set; }

    [StringLength(255)]
    public string? otherq { get; set; }

    [StringLength(15)]
    public string? hcsp_cnic { get; set; }

    [StringLength(20)]
    public string? hcsp_ptcl { get; set; }

    [StringLength(20)]
    public string? hcsp_phone { get; set; }

    [StringLength(20)]
    public string? hcsp_fax { get; set; }

    [StringLength(50)]
    public string? hcsp_email { get; set; }

    public int? is_reg_council { get; set; }

    [StringLength(25)]
    public string? councils { get; set; }

    [StringLength(100)]
    public string? reg_number { get; set; }

    [StringLength(50)]
    public string? reg_date { get; set; }

    [StringLength(255)]
    public string? hce_name { get; set; }

    public int? hce_establish_month { get; set; }

    public int? hce_establish_year { get; set; }

    [StringLength(50)]
    public string? division { get; set; }

    [StringLength(50)]
    public string? district { get; set; }

    [StringLength(50)]
    public string? tehsil { get; set; }

    [StringLength(1000)]
    public string? postal_address { get; set; }

    [StringLength(20)]
    public string? hce_ptcl { get; set; }

    [StringLength(20)]
    public string? hce_mobile { get; set; }

    [StringLength(20)]
    public string? hce_fax { get; set; }

    [StringLength(50)]
    public string? hce_email { get; set; }

    public int? hce_building_status { get; set; }

    [StringLength(50)]
    public string? building_ownership { get; set; }

    public int? hce_timing { get; set; }

    [StringLength(50)]
    public string? job_status { get; set; }

    public int? hce_type { get; set; }

    [StringLength(50)]
    public string? hospital_type { get; set; }

    public int? hce_sub_type { get; set; }

    [StringLength(50)]
    public string? hospital_or_opd { get; set; }

    public int? total_beds { get; set; }

    public int? hce_business_status { get; set; }

    [StringLength(50)]
    public string? business_status { get; set; }

    public int? hce_type_category { get; set; }

    public int? is_private_opd_multi { get; set; }

    public int? is_reg_with_phc { get; set; }

    [StringLength(255)]
    public string? hce_info_provider_name { get; set; }

    [StringLength(20)]
    public string? hce_info_provider_phone { get; set; }

    [StringLength(20)]
    public string? hce_info_provider_date { get; set; }

    public int? survey_phase { get; set; }

    [StringLength(255)]
    public string? phc_id { get; set; }

    [StringLength(50)]
    public string? flag { get; set; }

    public int UnReg_ID { get; set; }
}
