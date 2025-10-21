using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class Quack_Census_2024
{
    public double? ID { get; set; }

    [StringLength(255)]
    public string? DATA_COLLECTOR_NAME { get; set; }

    [StringLength(255)]
    public string? INITIAL_SUBMISSION_DATE { get; set; }

    [StringLength(255)]
    public string? ALREADY_EXISTING_IN_CENSUS_DB { get; set; }

    [StringLength(255)]
    public string? CENSUS_DB_ID { get; set; }

    [StringLength(255)]
    public string? PHC_REGISTRATION_STATUS { get; set; }

    [Column("PHC_REGISTRATION_NO#")]
    [StringLength(255)]
    public string? PHC_REGISTRATION_NO_ { get; set; }

    [StringLength(255)]
    public string? HCE_CURRENT_STATUS { get; set; }

    [StringLength(255)]
    public string? OWNER_NAME { get; set; }

    [StringLength(255)]
    public string? OWNER_QUALIFICATION { get; set; }

    [StringLength(255)]
    public string? OWNER_CNIC { get; set; }

    [StringLength(255)]
    public string? REGISTERED_WITH_COUNCIL { get; set; }

    [StringLength(255)]
    public string? REG_COUNCIL_NAME { get; set; }

    [StringLength(255)]
    public string? OWNER_REGISTRATION_NO { get; set; }

    [StringLength(255)]
    public string? HCE_NAME { get; set; }

    [StringLength(255)]
    public string? TYPE_OF_HEALTHCARE_PERSONAL { get; set; }

    [StringLength(255)]
    public string? HCSP_NAME { get; set; }

    [StringLength(255)]
    public string? HCSP_REGISTERED_COUNCIL { get; set; }

    [StringLength(255)]
    public string? HCSP_REGISTERED_WITH_COUNCIL { get; set; }

    [StringLength(255)]
    public string? HCSP_REG_COUNCIL_NAME { get; set; }

    [StringLength(255)]
    public string? HC_SERVICE_PROVIDER_MOBILE { get; set; }

    [StringLength(255)]
    public string? TYPE_OF_HCE_OWNERSHIP { get; set; }

    [StringLength(255)]
    public string? HCE_NAME1 { get; set; }

    [StringLength(255)]
    public string? HCE_TYPE { get; set; }

    [StringLength(255)]
    public string? UC { get; set; }

    [StringLength(255)]
    public string? HCE_SECTOR { get; set; }

    [StringLength(255)]
    public string? HCE_ADDRESS { get; set; }

    public double? TOTAL_BEDS { get; set; }

    public double? LATITUDE_OUTLETS_DETAIL { get; set; }

    public double? LONGITUDE_OUTLETS_DETAIL { get; set; }

    [StringLength(255)]
    public string? LATITUDE_HCE { get; set; }

    [StringLength(255)]
    public string? LONGITUDE_HCE { get; set; }

    [StringLength(255)]
    public string? EMERGENCY_SERVICES { get; set; }

    [StringLength(255)]
    public string? PHYSICAL_INFRASTRUCTURE { get; set; }

    [StringLength(255)]
    public string? CURRENT_STATUS { get; set; }
}
