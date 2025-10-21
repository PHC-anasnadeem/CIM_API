using CIM_Api.Common;
using CIM_Api.Models;
using DataAccess.BLL;
using DocumentFormat.OpenXml.Wordprocessing;
using LAP.API.Common;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Serilog;
using Service.Contracts;
using Service.Services;
using System.Data;
using System.Drawing;
using System.Text;
using static Dapper.SqlMapper;

namespace CIM_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PHCCensusData : ControllerBase
    {
        #region "Fields"
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly ItblRegRequestFromMobileAppService _itblRegRequestFromMobileAppService;
        private readonly ItblMobileUserService _itblMobileUserService;
        private readonly ItblMobileCategoryLookupService _itblMobileCategoryLookupService;
        private readonly ItblMobileCategoryTypeService _itblMobileCategoryTypeService;
        private readonly ItblMobileSubCategoryLookupService _itblMobileSubCategoryLookupService;
        private readonly Ivw_GetCensusUpDateDataService _censusUpDateDataService;
        private readonly ItblHCSP_DatabaseService _itblHCSP_DatabaseService;
        private readonly Ivw_GetCensus_PHC_DataService _GetCensus_PHC_DataService;
        private readonly ItblOrgTypeService _tblorgTypeservice;
        private readonly ItblMobileRegStatuService _tblmobileRegStatusService;
        private readonly ItblMobileActionLookupService _itblMobileActionLookupService;
        private readonly ItblMobileDistanceService _itblMobileDistanceService;
        private readonly Ivw_GetAllRoleWiseUserService _ivw_GetAllRoleWiseUserService;
        #endregion

        #region "Constructor"
        public PHCCensusData(
            IHttpContextAccessor httpContextAccessor, 
            IConfiguration configuration,
            ItblRegRequestFromMobileAppService itblRegRequestFromMobileAppService,
            ItblMobileUserService itblMobileUserService,
            ItblMobileCategoryLookupService itblMobileCategoryLookupService,
            ItblMobileCategoryTypeService itblMobileCategoryTypeService,
            ItblMobileSubCategoryLookupService itblMobileSubCategoryLookupService,
            Ivw_GetCensusUpDateDataService censusUpDateDataService,
            ItblHCSP_DatabaseService itblHCSP_DatabaseService,
            Ivw_GetCensus_PHC_DataService getCensus_PHC_DataService,
            ItblOrgTypeService tblorgTypeservice,
            ItblMobileRegStatuService tblmobileRegStatusService,
            ItblMobileActionLookupService itblMobileActionLookupService,
            ItblMobileDistanceService itblMobileDistanceService,
            Ivw_GetAllRoleWiseUserService ivw_GetAllRoleWiseUserService)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _itblRegRequestFromMobileAppService = itblRegRequestFromMobileAppService;
            _itblMobileUserService = itblMobileUserService;
            _itblMobileCategoryLookupService = itblMobileCategoryLookupService;
            _itblMobileCategoryTypeService = itblMobileCategoryTypeService;
            _itblMobileSubCategoryLookupService = itblMobileSubCategoryLookupService;
            _censusUpDateDataService = censusUpDateDataService;
            _itblHCSP_DatabaseService = itblHCSP_DatabaseService;
            _GetCensus_PHC_DataService = getCensus_PHC_DataService;
            _tblorgTypeservice = tblorgTypeservice;
            _tblmobileRegStatusService = tblmobileRegStatusService;
            _itblMobileActionLookupService = itblMobileActionLookupService;
            _itblMobileDistanceService = itblMobileDistanceService;
            _ivw_GetAllRoleWiseUserService = ivw_GetAllRoleWiseUserService;
        }
        #endregion

        #region "App Submit"
        [HttpPost("AppSubmit")]
        public IActionResult AppSubmit(string sectortype, string DeviceToken, string hcename, string hceaddress, string designation, string hcspname, string cnic, string mobileno) 
        {
                 var message = new ShowMessage();
            try
            {
               
                tblRegRequestFromMobileApp _hcspDataBase = new tblRegRequestFromMobileApp();

                _hcspDataBase.dataType = sectortype;
                _hcspDataBase.orgName = hcename;
                _hcspDataBase.Address = hceaddress;
                _hcspDataBase.Designation = designation;
                _hcspDataBase.PersonName = hcspname;
                _hcspDataBase.CNIC = cnic;
                _hcspDataBase.MobileNumber = mobileno;

                _itblRegRequestFromMobileAppService.InserttblRegRequestFromMobileApp(_hcspDataBase);
                message.MID = 1;
                message.MText = "Record Save successfully";
            }
            catch (Exception exc)
            {
                message.MID = 0;
                message.MText = exc.Message;
            }
            Log.Fatal("AppSubmit");
            return Ok(message);
        }
        #endregion

        #region "GetNearestLocations"
        [HttpGet("GetNearestLocations")]
        public IActionResult GetNearestLocations(string Latitude, string Longitude)
        {
            var message = new ShowMessage();
            try
            {

                DataSet ds = new DataSet();
                List<SqlParameter> param = new List<SqlParameter>();
                param.Add(new SqlParameter("@lat", Latitude));
                param.Add(new SqlParameter("@lng", Longitude));

                ds = _itblMobileUserService.ExcuteSp("[dbo].[proc_GetNearestLocationByGivenLat_Lng_New]", param, 1);

                return Ok(ds);
            }
            catch (Exception exc)
            {
                message.MID = 0;
                message.MText = exc.Message;
            }
            Log.Fatal("GetNearestLocations");
            return Ok(message);
        }

        private object? ConvertToJson(DataSet ds)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.Converters.Add(new CustomDataSetConverter());
            settings.Formatting = Formatting.Indented;

            string json = JsonConvert.SerializeObject(ds, settings);
            return ds;
        }
        #endregion

        #region "GetRegStatusLevel1"
        [HttpGet("GetRegStatusLevel1")]
        public IActionResult GetRegStatusLevel1()
        {
            try
            {

                var tblmobilelookupList = _itblMobileCategoryLookupService
                    .GettblMobileCategoryLookups(x => x.isDeleted == 0)
                    .Select(obj => new ShowRegLevel1
                    {
                        ID = obj.PKID,
                        StatusLevel1 = obj.CategoryDesc
                    })
                    .Distinct()
                    .OrderBy(b => b.ID)
                    .ToList();

                // Add "Please Select" at top
                var finalList = new List<ShowRegLevel1>
                    {
                        new ShowRegLevel1 { StatusLevel1 = "Please Select" }
                    };

                finalList.AddRange(tblmobilelookupList);

                Log.Fatal("GetRegStatusLevel1");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetRegStatusLevel1");
                return StatusCode(500, new { message = "An error occurred while fetching data." });
            }
        }
        #endregion

        #region "GetCategoryType"
        [HttpGet("GetCategoryType")]
        public IActionResult GetCategoryType()
        {
            try
            {

                var tblmobilecategoryType = _itblMobileCategoryTypeService
                    .GettblMobileCategoryTypes(x => x.isDeleted == 0)
                    .Select(obj => new ShowMainActions
                    {
                        PKID = obj.PKID,
                        TypeDesc = obj.TypeDesc,
                        Definition = obj.Definition,
                        FIRAssociated = obj.FIRAssociated,
                        RoleID = obj.RoleID,
                        StatusID = obj.StatusID
                    })
                    .Distinct()
                    .OrderBy(b => b.PKID)
                    .ToList();

                // Add "Please Select" at top
                var finalList = new List<ShowMainActions>
                    {
                        new ShowMainActions { TypeDesc = "Please Select" }
                    };

                finalList.AddRange(tblmobilecategoryType);

                Log.Fatal("GetCategoryType");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetCategoryType");
                return StatusCode(500, new { message = "An error occurred while fetching data." });
            }
        }
        #endregion

        #region "GetMainActions"
        [HttpGet("GetMainActions")]
        public IActionResult GetMainActions()
        {
            try
            {

                var tblmobilecategoryType = _itblMobileCategoryTypeService
                    .GettblMobileCategoryTypes(x => x.isDeleted == 0)
                    .Select(obj => new ShowMainActions
                    {
                        PKID = obj.PKID,
                        TypeDesc = obj.TypeDesc,
                        Definition = obj.Definition,
                        FIRAssociated = obj.FIRAssociated
                    })
                    .Distinct()
                    .OrderBy(b => b.PKID)
                    .ToList();

                // Add "Please Select" at top
                var finalList = new List<ShowMainActions>
                    {
                        new ShowMainActions { TypeDesc = "Please Select" }
                    };

                finalList.AddRange(tblmobilecategoryType);

                Log.Fatal("GetMainActions");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetMainActions");
                return StatusCode(500, new { message = "An error occurred while fetching data." });
            }
        }
        #endregion

        #region "GetSubActions"
        [HttpGet("GetSubActions")]
        public IActionResult GetSubActions()
        {
            try
            {
                var tblmobilecategoryList = _itblMobileCategoryLookupService
                    .GettblMobileCategoryLookups(x => x.isDeleted == 0)
                    .Select(obj => new ShowSubActions
                    {
                        PKID = obj.PKID,
                        CategoryType = obj.CategoryType,
                        CategoryDesc = obj.CategoryDesc,
                        Definition = obj.Definition
                    })
                    .OrderBy(b => b.PKID)
                    .ToList();

                var finalList = new List<ShowSubActions>
        {
            new ShowSubActions { CategoryDesc = "Please Select" }
        };

                finalList.AddRange(tblmobilecategoryList);

                Log.Fatal("GetSubActions");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetSubActions");
                return StatusCode(500, new { message = "An error occurred while fetching data." });
            }
        }
        #endregion

        #region "GetRegStatusLevel2"
        [HttpGet("GetRegStatusLevel2")]
        public IActionResult GetRegStatusLevel2(string id)
        {
            try
            {
                int iID = 0;
                int.TryParse(id, out iID);

                var tblmobileSubCategoryList = _itblMobileSubCategoryLookupService
                    .GettblMobileSubCategoryLookups(x => x.FK_MobileCategoryLookup_PKID == iID && x.isDeleted == 0)
                    .Select(obj => new ShowRegLevel2
                    {
                        ID = obj.PKID,
                        StatusLevel2 = obj.SubCategoryDesc
                    })
                    .OrderBy(b => b.StatusLevel2)
                    .ToList();

                // Add “Please Select” at top
                var finalList = new List<ShowRegLevel2>
                    {
                        new ShowRegLevel2 { StatusLevel2 = "Please Select" }
                    };

                finalList.AddRange(tblmobileSubCategoryList);

                Log.Fatal("GetRegStatusLevel2");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetRegStatusLevel2");
                return StatusCode(500, new { message = "An error occurred while fetching data." });
            }
        }
        #endregion

        #region "GetSubCategoryType"
        [HttpGet("GetSubCategoryType")]
        public IActionResult GetSubCategoryType(string id)
        {
            try
            {
                var tblmobilecategoryList = _itblMobileCategoryLookupService
                    .GettblMobileCategoryLookups(x => x.CategoryType == id && x.isDeleted == 0)
                    .Select(obj => new ShowRegLevel2
                    {
                        ID = obj.PKID,
                        StatusLevel2 = obj.CategoryDesc
                    })
                    .OrderBy(b => b.ID)
                    .ToList();

                // Add "Please Select" at the top
                var finalList = new List<ShowRegLevel2>
        {
            new ShowRegLevel2 { StatusLevel2 = "Please Select" }
        };

                finalList.AddRange(tblmobilecategoryList);

                Log.Fatal("GetSubCategoryType");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetSubCategoryType");
                return StatusCode(500, new { message = "An error occurred while fetching data." });
            }
        }
        #endregion

        #region "GetSubCategoryTypes"
        [HttpGet("GetSubCategoryTypes")]
        public IActionResult GetSubCategoryTypes()
        {
            try
            {
                var tblmobilecategoryList = _itblMobileCategoryLookupService
                    .GettblMobileCategoryLookups(x => x.isDeleted == 0)
                    .Select(obj => new ShowSubCatType
                    {
                        ID = obj.PKID,
                        CategoryTypeID = obj.CategoryType,
                        StatusLevel2 = obj.CategoryDesc,
                        RoleID = obj.RoleID,
                        StatusID = obj.StatusID
                    })
                    .OrderBy(b => b.ID)
                    .ToList();

                // Add "Please Select" at the top
                var finalList = new List<ShowSubCatType>
        {
            new ShowSubCatType { StatusLevel2 = "Please Select" }
        };

                finalList.AddRange(tblmobilecategoryList);

                Log.Fatal("GetSubCategoryTypes");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetSubCategoryTypes");
                return StatusCode(500, new { message = "An error occurred while fetching data." });
            }
        }
        #endregion

        #region "GetGetHCEDetail"
        [HttpGet("GetGetHCEDetail")]
        public IActionResult GetGetHCEDetail(string id)
        {
            try
            {
                int iID = 0;
                int.TryParse(id, out iID);

                // First try to get from vw_GetCensusUpDateData
                var censusUpdateData = _censusUpDateDataService
                    .Getvw_GetCensusUpDateDatas(x => x.final_id == iID)
                    .OrderByDescending(m => m.final_id)
                    .Take(1)
                    .ToList();

                List<ShowHCEDetail> lstHceDetail = new List<ShowHCEDetail>();

                if (censusUpdateData != null && censusUpdateData.Count > 0)
                {
                    lstHceDetail = censusUpdateData.Select(obj => new ShowHCEDetail
                    {
                        HCEName = obj.Name,
                        HCEAddress = obj.Address,
                        District = obj.District,
                        SectorType = obj.Sector_Type,
                        OrgType = obj.HCE_Cat_Type,
                        HCSPType = obj.HCE_Type,
                        HCSPName = obj.HCSP_Name,
                        HCSPSO = obj.HCSP_SO,
                        HCSPCNIC = obj.CNICNo,
                        HCSPContactNo = obj.ContactNo,
                        RegNum = obj.CensusRegNum ?? "",
                        RegStatus = obj.is_reg_with_phc == "0" ? "No" : "Yes",
                        CouncilStatus = obj.is_reg_council == false ? "No" : "Yes",
                        CouncilNum = obj.CouncilNo ?? "",
                        CouncilName = obj.council ?? "",
                        RemarksByPHCSurveyor = obj.RemarksByPHCSurveyor,
                        CategoryFromLookup = obj.CategoryFromLookup?.ToString(),
                        SubCategoryFromLookup = obj.SubCategoryFromLookup?.ToString(),
                        LastVisitedBy = obj.InsertedBy?.ToString(),
                        RecordLockedForUpdate = obj.RecordLockedForUpdate == 0 ? "Yes" : "No",
                        CategoryDesc = obj.CategoryDesc,
                        SubCategoryDesc = obj.SubCategoryDesc,
                        TypeDesc = obj.TypeDesc,
                        LastVisitedStatus = obj.LastVisitedStatus,
                        ActionTakenFromLookup = obj.ActionTakenFromLookup?.ToString(),
                        ActionDesc = obj.ActionDesc,
                        lat = obj.Lat == null ? 0.0 : Convert.ToDouble(obj.Lat),
                        lng = obj.Lng == null ? 0.0 : Convert.ToDouble(obj.Lng),
                        RegType = obj.RegType,
                        total_beds = obj.total_beds == null ? 0 : Convert.ToDouble(obj.total_beds),
                        QuackCategory = obj.QuackCategory,
                        QuackCategoryOther = obj.QuackCategoryOther,
                        UserName = obj.UploadedName,
                        LastVisitedDate = obj.VisitedDate,
                        CurrentLoc = obj.CurrentLoc?.ToString(),
                        CorrectLoc = obj.CorrectLoc?.ToString(),
                        DistanceDiff = obj.DistanceDiff?.ToString(),
                        MarkSurvCount = obj.MarkForSurveillanceCount?.ToString()
                    }).ToList();
                }
                else
                {
                    // Fallback: Get data from vw_GetCensus_PHC_Data
                    var censusPhcData = _censusUpDateDataService
                        .Getvw_GetCensusUpDateDatas(x => x.final_id == iID)
                        .ToList();

                    lstHceDetail = censusPhcData.Select(obj => new ShowHCEDetail
                    {
                        HCEName = obj.Name ?? "",
                        HCEAddress = obj.Address ?? "",
                        District = obj.District ?? "",
                        SectorType = obj.Sector_Type ?? "",
                        OrgType = obj.HCE_Cat_Type ?? "",
                        HCSPType = obj.HCE_Type ?? "",
                        HCSPName = obj.HCSP_Name ?? "",
                        HCSPSO = obj.hcsp_sodowo ?? "",
                        HCSPCNIC = obj.CNICNo ?? "",
                        HCSPContactNo = obj.ContactNo ?? "",
                        RegNum = obj.CensusRegNum ?? "",
                        RegStatus = (obj.is_reg_with_phc == "0" || string.IsNullOrEmpty(obj.is_reg_with_phc)) ? "No" : "Yes",
                        CouncilStatus = (obj.is_reg_council == false) ? "No" : "Yes",
                        CouncilNum = obj.CouncilNo ?? "",
                        CouncilName = obj.councils ?? "",
                        RemarksByPHCSurveyor = obj.RemarksByPHCSurveyor ?? "",
                        CategoryFromLookup = obj.CategoryFromLookup?.ToString() ?? "",
                        SubCategoryFromLookup = obj.SubCategoryFromLookup?.ToString() ?? "",
                        LastVisitedBy = obj.LastVisitedBy ?? "",
                        RecordLockedForUpdate = (Convert.ToInt32(obj.RecordLockedForUpdate) == 0) ? "No" : "Yes",
                        CategoryDesc = obj.CategoryDesc ?? "",
                        SubCategoryDesc = obj.SubCategoryDesc ?? "",
                        TypeDesc = obj.TypeDesc ?? "",
                        LastVisitedStatus = obj.LastVisitedStatus ?? "",
                        ActionTakenFromLookup = obj.ActionTakenFromLookup?.ToString() ?? "",
                        ActionDesc = obj.ActionDesc ?? "",
                        lat = obj.lat ?? 0.0,            
                        lng = obj.lng ?? 0.0,                   
                        RegType = obj.RegType ?? "",
                        total_beds = Convert.ToDouble(obj.total_beds),
                        QuackCategory = obj.QuackCategory ?? "",
                        QuackCategoryOther = obj.QuackCategoryOther ?? "",
                        UserName = obj.UploadedName ?? "",
                        LastVisitedDate = obj.VisitedDate,      
                        CurrentLoc = "0",
                        CorrectLoc = "0",
                        DistanceDiff = "0",
                        MarkSurvCount = "0"
                    }).ToList();


                }

                Log.Fatal("GetGetHCEDetail");
                return Ok(lstHceDetail);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetGetHCEDetail");
                return StatusCode(500, new { message = "An error occurred while fetching data." });
            }
        }
        #endregion

        #region "GetHCEDetailPHC"
        [HttpGet("GetHCEDetailPHC")]
        public IActionResult GetHCEDetailPHC(string id)
        {
            try
            {
                if (!int.TryParse(id, out int iID))
                    return BadRequest(new { message = "Invalid ID format." });

                var lstHceDetail = _itblHCSP_DatabaseService
                    .GettblHCSP_Databases(a => a.uu_db_id == iID)
                    .Select(obj => new ShowHCEDetail
                    {
                        HCEName = obj.orgName,
                        HCEAddress = obj.Address,
                        District = obj.District,
                        SectorType = obj.dataType,
                        OrgType = obj.orgName,
                        HCSPType = obj.Designation,
                        HCSPName = obj.PersonName,
                        HCSPSO = "",
                        HCSPCNIC = obj.CNIC_Number,
                        HCSPContactNo = obj.MobileNumber,
                        RegNum = obj.phcRegistrationNumber ?? "",
                        RegStatus = obj.PhcLicenseType ?? "",
                        CouncilStatus = string.IsNullOrEmpty(obj.registrationType) ? "No" : "Yes",
                        CouncilNum = obj.registrationNumber ?? "",
                        CouncilName = obj.registrationType ?? "",
                        RemarksByPHCSurveyor = "",
                        CategoryFromLookup = "",
                        SubCategoryFromLookup = "",
                        LastVisitedBy = "",
                        RecordLockedForUpdate = "",
                        CategoryDesc = "",
                        SubCategoryDesc = "",
                        TypeDesc = "",
                        LastVisitedStatus = "",
                        ActionTakenFromLookup = "",
                        ActionDesc = "",
                        lat = 0.0,
                        lng = 0.0,
                        RegType = "",
                        total_beds = obj.bedStrength == null ? 0.0 : Convert.ToDouble(obj.bedStrength),
                        QuackCategory = "",
                        QuackCategoryOther = "",
                        UserName = "",
                        CorrectLoc = "0",
                        CurrentLoc = "0",
                        DistanceDiff = "0",
                        LastVisitedDate = null,
                        MarkSurvCount = "0"
                    })
                    .OrderBy(b => b.HCEName)
                    .ToList();

                Log.Fatal("GetHCEDetailPHC");
                return Ok(lstHceDetail);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetHCEDetailPHC");
                return StatusCode(500, new { message = "An error occurred while fetching HCE details." });
            }
        }
        #endregion

        #region "GetDivisions"
        [HttpGet("GetDivisions")]
        public IActionResult GetDivisions()
        {
            try
            {
                // Fetch data from service (similar to your EF query)
                var divisionList = _GetCensus_PHC_DataService
                    .Getvw_GetCensus_PHC_Datas() 
                    .Select(obj => new ShowDivisions
                    {
                        Division = obj.division
                    })
                    .Distinct()
                    .OrderBy(b => b.Division)
                    .ToList();

                // Add "Please Select" as the first record
                var finalList = new List<ShowDivisions>
        {
            new ShowDivisions { Division = "Please Select" }
        };
                finalList.AddRange(divisionList);

                Log.Fatal("GetDivisions");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetDivisions");
                return StatusCode(500, new { message = "An error occurred while fetching division data." });
            }
        }
        #endregion

        #region "GetDistrictsByDivision"
        [HttpGet("GetDistrictsByDivision/{division}")]
        public IActionResult GetDistrictsByDivision(string division)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(division))
                    return BadRequest(new { message = "Division parameter is required." });

                // Fetch data using your service (replace service name/method as needed)
                var districtList = _GetCensus_PHC_DataService
                    .Getvw_GetCensus_PHC_Datas(x => x.division == division)
                    .Select(obj => new ShowDistricts
                    {
                        Division = obj.division,
                        District = obj.district
                    })
                    .Distinct()
                    .OrderBy(b => b.District)
                    .ToList();

                // Add default "Please Select" option
                var finalList = new List<ShowDistricts>
        {
            new ShowDistricts { Division = "Please Select", District = "Please Select" }
        };
                finalList.AddRange(districtList);

                Log.Fatal("GetDistrictsByDivision");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetDistrictsByDivision");
                return StatusCode(500, new { message = "An error occurred while fetching district data." });
            }
        }
        #endregion

        #region "GetDistricts"
        [HttpGet("GetDistricts")]
        public IActionResult GetDistricts()
        {
            try
            {
                // Fetch data from service (replace with your actual service name/method)
                var districtList = _GetCensus_PHC_DataService
                    .Getvw_GetCensus_PHC_Datas()
                    .Select(obj => new ShowDistricts
                    {
                        Division = obj.division,
                        District = obj.district
                    })
                    .Distinct()
                    .OrderBy(b => b.District)
                    .ToList();

                // Add default "Please Select" option
                var finalList = new List<ShowDistricts>
        {
            new ShowDistricts { Division = "Please Select", District = "Please Select" }
        };
                finalList.AddRange(districtList);

                Log.Fatal("GetDistricts");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetDistricts");
                return StatusCode(500, new { message = "An error occurred while fetching district data." });
            }
        }
        #endregion

        #region "GetPWSDistricts"
        [HttpGet("GetPWSDistricts")]
        public IActionResult GetPWSDistricts()
        {
            try
            {

                var districtList = _itblHCSP_DatabaseService
                    .GettblHCSP_Databases() 
                    .Select(obj => new ShowPWSDistricts
                    {
                        District = obj.District
                    })
                    .Distinct()
                    .OrderBy(b => b.District)
                    .ToList();

                // Add "Please Select" as first record
                var finalList = new List<ShowPWSDistricts>
        {
            new ShowPWSDistricts { District = "Please Select" }
        };
                finalList.AddRange(districtList);

                Log.Fatal("GetPWSDistricts");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetPWSDistricts");
                return StatusCode(500, new { message = "An error occurred while fetching PWS district data." });
            }
        }
        #endregion

        #region "GetAllTehsils"
        [HttpGet("GetAllTehsils")]
        public IActionResult GetAllTehsils()
        {
            try
            {
                var tehsilList = _GetCensus_PHC_DataService
                    .Getvw_GetCensus_PHC_Datas() 
                    .Select(obj => new ShowTehsils
                    {
                        District = obj.district,
                        Tehsil = obj.tehsil
                    })
                    .Distinct()
                    .OrderBy(b => b.Tehsil)
                    .ToList();

                var finalList = new List<ShowTehsils>
        {
            new ShowTehsils { District = "Please Select", Tehsil = "Please Select" }
        };
                finalList.AddRange(tehsilList);

                Log.Fatal("GetAllTehsils");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetAllTehsils");
                return StatusCode(500, new { message = "An error occurred while fetching tehsil data." });
            }
        }
        #endregion

        #region "GetTehsils"
        [HttpGet("GetTehsils/{district}")]
        public IActionResult GetTehsils(string district)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(district))
                    return BadRequest(new { message = "District parameter is required." });

                var tehsilList = _GetCensus_PHC_DataService
                    .Getvw_GetCensus_PHC_Datas(x => x.district == district)
                    .Select(obj => new ShowTehsils
                    {
                        District = obj.district,
                        Tehsil = obj.tehsil
                    })
                    .Distinct()
                    .OrderBy(b => b.Tehsil)
                    .ToList();

                var finalList = new List<ShowTehsils>
        {
            new ShowTehsils { District = "Please Select", Tehsil = "Please Select" }
        };
                finalList.AddRange(tehsilList);

                Log.Fatal("GetTehsils");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetTehsils");
                return StatusCode(500, new { message = "An error occurred while fetching tehsil data." });
            }
        }
        #endregion

        #region "GetSectorType"
        [HttpGet("GetSectorType")]
        public IActionResult GetSectorType()
        {
            try
            {
             
                var sectorList = _GetCensus_PHC_DataService
                    .Getvw_GetCensus_PHC_Datas() 
                    .Select(obj => new SectorType
                    {
                        Sector = obj.sector_type
                    })
                    .Distinct()
                    .OrderBy(b => b.Sector)
                    .ToList();

               
                var finalList = new List<SectorType>
        {
            new SectorType { Sector = "Please Select" }
        };
                finalList.AddRange(sectorList);

                Log.Fatal("GetSectorType");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetSectorType");
                return StatusCode(500, new { message = "An error occurred while fetching sector type data." });
            }
        }
        #endregion

        #region "GetCouncilType"
        [HttpGet("GetCouncilType")]
        public IActionResult GetCouncilType()
        {
            try
            {

                var councilList = _GetCensus_PHC_DataService
                    .Getvw_GetCensus_PHC_Datas(x => x.councils != null)
                    .Select(obj => new CouncilType
                    {
                        Council = obj.councils
                    })
                    .Distinct()
                    .OrderBy(b => b.Council)
                    .ToList();

                var finalList = new List<CouncilType>
        {
            new CouncilType { Council = "Please Select" }
        };
                finalList.AddRange(councilList);
                finalList.Add(new CouncilType { Council = "Not Available" });

                Log.Fatal("GetCouncilType");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetCouncilType");
                return StatusCode(500, new { message = "An error occurred while fetching council types." });
            }
        }
        #endregion

        #region "GetOrgType"
        [HttpGet("GetOrgType")]
        public IActionResult GetOrgType()
        {
            try
            {

                var orgTypes = _tblorgTypeservice
                    .GettblOrgTypes()
                    .Select(x => new OrgType
                    {
                        OrgTypeName = x.OrgTypeDesc
                    })
                    .OrderBy(x => x.OrgTypeName)
                    .ToList();

                var finalList = new List<OrgType>
        {
            new OrgType { OrgTypeName = "Please Select" }
        };
                finalList.AddRange(orgTypes);

                Log.Fatal("GetOrgType");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                Log.Error(exc, "Error in GetOrgType");
                return StatusCode(500, new { message = "An error occurred while fetching organization types." });
            }
        }
        #endregion

        #region "GetPWSOrgType"
        [HttpGet("GetPWSOrgType")]
        public IActionResult GetPWSOrgType()
        {
            try
            {
                var orgTypes = _itblHCSP_DatabaseService.GettblHCSP_Databases()
                    .Where(a => !string.IsNullOrEmpty(a.orgType))
                    .Select(a => new OrgType
                    {
                        OrgTypeName = a.orgType
                    })
                    .Distinct()
                    .OrderBy(a => a.OrgTypeName)
                    .ToList();

                var finalList = new List<OrgType>
                    {
                        new OrgType { OrgTypeName = "Please Select" }
                    };

                finalList.AddRange(orgTypes);

                log.Fatal("GetPWSOrgType");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                return StatusCode(500, new { message = "An error occurred while fetching PWS organization types." });
            }
        }
        #endregion

        #region "GetRegStatus"
        [HttpGet("GetRegStatus")]
        public IActionResult GetRegStatus()
        {
            try
            {
                var regStatusList = _tblmobileRegStatusService.GettblMobileRegStatus()
                    .Select(obj => new RegStatus
                    {
                        ID = obj.PKID,
                        StatusDesc = obj.RegStatusDesc
                    })
                    .Distinct()
                    .OrderBy(b => b.ID)
                    .ToList();

                var finalList = new List<RegStatus>
                        {
                            new RegStatus { StatusDesc = "Please Select" }
                        };

                finalList.AddRange(regStatusList);

                log.Fatal("GetRegStatus");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                return StatusCode(500, new { message = "An error occurred while fetching registration statuses." });
            }
        }
        #endregion

        #region "GetAllActions"
        [HttpGet("GetAllActions")]
        public IActionResult GetAllActions()
        {
            try
            {
                var actions = _itblMobileActionLookupService.GettblMobileActionLookups()
                    .Select(obj => new ShowAction
                    {
                        ID = obj.PKID,
                        ActionName = obj.ActionDesc
                    })
                    .Distinct()
                    .OrderBy(a => a.ID)
                    .ToList();

                var finalList = new List<ShowAction>
        {
            new ShowAction { ActionName = "Please Select" }
        };

                finalList.AddRange(actions);

                log.Fatal("GetAllActions");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                return StatusCode(500, new { message = "An error occurred while fetching actions." });
            }
        }
        #endregion

        #region "GetAllDistances"
        [HttpGet("GetAllDistances")]
        public IActionResult GetAllDistances()
        {
            try
            {
                var distances = _itblMobileDistanceService.GettblMobileDistances()
                    .Select(obj => new ShowDistance
                    {
                        ID = obj.PKID,
                        DistanceDesc = obj.DistanceDesc
                    })
                    .Distinct()
                    .OrderBy(b => b.ID)
                    .ToList();

                var finalList = new List<ShowDistance>
        {
            new ShowDistance { DistanceDesc = "Please Select" }
        };

                finalList.AddRange(distances);

                log.Fatal("GetAllDistances");
                return Ok(finalList);
            }
            catch (Exception exc)
            {
                return StatusCode(500, new { message = "An error occurred while fetching distances." });
            }
        }
        #endregion

        #region "TestAPI"
        [HttpGet("TestAPI")]
        public IActionResult TestAPI(
            string strToken,string District,string Tehsil,string DataType = "",string orgType = "",string Councile = "",string Status = "",string Category = "",string From = "",string To = "",string Lvs = "",string RegNum = "",string HCEName = "",string Latitude = "",string Longitude = "",string Distance = "")
        {
            var message = new ShowMessage();
            try
            {
                // Start building WHERE clause dynamically
                var strWhere = new StringBuilder(" WHERE 1=1");

                if (!string.IsNullOrEmpty(District))
                    strWhere.Append($" AND district LIKE '{District}'");

                if (!string.IsNullOrEmpty(Tehsil))
                    strWhere.Append($" AND tehsil LIKE '{Tehsil}'");

                // ----- Status conditions -----
                if (int.TryParse(Status, out int iStatus))
                {
                    switch (iStatus)
                    {
                        case 1:
                            strWhere.Append(" AND PhcLicenseType LIKE 'Reg'");
                            break;
                        case 2:
                            strWhere.Append(" AND PhcLicenseType LIKE 'Reg/PL'");
                            break;
                        case 3:
                            strWhere.Append(" AND PhcLicenseType LIKE 'Reg/PL/RL'");
                            break;
                        case 4:
                            strWhere.Append(" AND is_reg_with_phc = 0");
                            break;
                        case 5:
                            strWhere.Append(" AND is_reg_council = 0");
                            break;
                        case 6:
                            strWhere.Append(" AND Source LIKE 'Census-2024'");
                            break;
                    }
                }

                // ----- Category-based filtering -----
                if (int.TryParse(Category, out int iCat))
                {
                    switch (iCat)
                    {
                        case 1:
                            strWhere.Append(" AND total_beds >= 50");
                            break;
                        case 2:
                            strWhere.Append(" AND total_beds > 0 AND total_beds < 50");
                            break;
                        case 3:
                            strWhere.Append(" AND total_beds = 0");
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(DataType))
                    strWhere.Append($" AND sector_type LIKE '{DataType}'");

                if (!string.IsNullOrEmpty(orgType))
                    strWhere.Append($" AND HCE_Cat_Type LIKE '{orgType}'");

                if (!string.IsNullOrEmpty(Councile))
                    strWhere.Append($" AND councils LIKE '{Councile}'");

                // ----- Bed Range -----
                if (!string.IsNullOrEmpty(From) && string.IsNullOrEmpty(To))
                    strWhere.Append($" AND total_beds >= {From}");
                else if (string.IsNullOrEmpty(From) && !string.IsNullOrEmpty(To))
                    strWhere.Append($" AND total_beds <= {To}");
                else if (!string.IsNullOrEmpty(From) && !string.IsNullOrEmpty(To))
                    strWhere.Append($" AND total_beds BETWEEN {From} AND {To}");

                // ----- Lookup -----
                if (!string.IsNullOrEmpty(Lvs) && int.TryParse(Lvs, out int iLvs))
                    strWhere.Append($" AND CategoryFromLookup = {iLvs}");

                if (!string.IsNullOrEmpty(RegNum))
                    strWhere.Append($" AND phcRegistrationNumber LIKE '{RegNum}'");

                if (!string.IsNullOrEmpty(HCEName))
                    strWhere.Append($" AND [Name] LIKE '%{HCEName}%'");

                // ----- Location Filter -----
                if (!string.IsNullOrEmpty(Latitude) && !string.IsNullOrEmpty(Longitude) && !string.IsNullOrEmpty(Distance))
                {
                    strWhere.Clear();
                    strWhere.Append($"EXEC proc_GetNearestLocationByGivenLat_Lng_Custome_Distance {Latitude}, {Longitude}, {Distance}");
                }

                // Prepare Response
                message.MID = 0;
                message.MText = strWhere.ToString();

                log.Fatal("TestAPI");
                return Ok(message);
            }
            catch (Exception exc)
            {
                return StatusCode(500, new { message = "An error occurred while building query." });
            }
        }
        #endregion

        #region "GetAccountInfo"
        [HttpGet("GetAccountInfo")]
        public IActionResult GetAccountInfo(string username, string userpassword, string RoleID)
        {
            ShowMessage message = new ShowMessage();
            KeyList keyList = new KeyList();

            try
            {
                    string _key = keyList.key();
                    string strPassword = PasswordUtility.EncryptString(userpassword);

                    int.TryParse(RoleID, out int iRoleID);

                    var user = _ivw_GetAllRoleWiseUserService.Getvw_GetAllRoleWiseUsers()
                        .FirstOrDefault(x =>
                            x.LoginID == username &&
                            x.UserPassword == strPassword &&
                            x.isActive == true &&
                            x.MobileRolePKID == iRoleID &&
                            x.isMobile == true);

                    if (user != null)
                    {
                        message.MID = 1;
                        message.MText = user.UserName;
                        message.isEdit = user.isEdit;
                        message.isStat = user.isState;
                        message.UserID = user.PKID;
                        message.RoleID = user.MobileRolePKID;
                        message.RoleName = user.RoleName;
                        message.key = _key;

                    }
                    else
                    {
                        message.MID = 0;
                        message.MText = "You are not an authorized user.";
                    }
                
            }
            catch (Exception ex)
            {
                message.MID = 0;
                message.MText = "An error occurred during login. Please try again.";
            }

            log.Fatal("GetAccountInfo");
            return Ok(message);
        }
        #endregion

        #region "ChangeUserPassword"
        [HttpPost("ChangeUserPassword")]
        public IActionResult ChangeUserPassword(string username, string oldPassword, string userpassword)
        {
            ShowMessage message = new ShowMessage();

            try
            {

                if (string.IsNullOrWhiteSpace(username) ||
                      string.IsNullOrWhiteSpace(oldPassword) ||
                      string.IsNullOrWhiteSpace(userpassword))
                {
                    message.MID = 0;
                    message.MText = "All fields are required.";
                    return BadRequest(message);
                }

                string encryptedNewPassword = PasswordUtility.EncryptString(userpassword);
                    string encryptedOldPassword = PasswordUtility.EncryptString(oldPassword);

                    var user = _itblMobileUserService.GettblMobileUsers(x => x.LoginID == username && x.UserPassword == encryptedOldPassword)
                        .FirstOrDefault();

                    if (user != null)
                    {
                        user.UserPassword = encryptedNewPassword;
                      _itblMobileUserService.UpdatetblMobileUser(user);

                        message.MID = 1;
                        message.MText = "Password changed successfully.";
                    }
                    else
                    {
                        message.MID = 0;
                        message.MText = "Invalid username or old password.";
                    }
                

                log.Fatal("ChangeUserPassword");
                return Ok(message);
            }
            catch (Exception ex)
            {
                message.MID = 0;
                message.MText = "An error occurred while changing the password. Please try again.";
                return StatusCode(500, message);
            }
        }
        #endregion

        #region "GetTotalHCE"
        [HttpGet("GetTotalHCE")]
        public IActionResult GetTotalHCE(
            string strToken,string District,string Tehsil,string DataType = "",string orgType = "",string Councile = "",string Status = "",string Category = "",string From = "",string To = "",string Lvs = "",string RegNum = "",string HCEName = "",string Latitude = "",string Longitude = "",string Distance = "",string Cnic = "")
        {
            ShowMessage message = new ShowMessage();

            try
            {
                // 🧩 Build dynamic WHERE clause
                var filters = new List<string>();

                if (!string.IsNullOrWhiteSpace(District))
                    filters.Add($"district LIKE '{District}'");

                if (!string.IsNullOrWhiteSpace(Tehsil))
                    filters.Add($"tehsil LIKE '{Tehsil}'");

                // Status filter
                if (int.TryParse(Status, out int iStatus))
                {
                    switch (iStatus)
                    {
                        case 1: filters.Add("PhcLicenseType LIKE 'Reg'"); break;
                        case 2: filters.Add("PhcLicenseType LIKE 'Reg/PL'"); break;
                        case 3: filters.Add("PhcLicenseType LIKE 'Reg/PL/RL'"); break;
                        case 4: filters.Add("is_reg_with_phc = 0"); break;
                        case 5: filters.Add("is_reg_council = 0"); break;
                        case 6: filters.Add("Source LIKE 'Census-2024'"); break;
                    }
                }

                // Category filter
                if (int.TryParse(Category, out int iCat))
                {
                    if (iCat == 1) filters.Add("total_beds >= 50");
                    else if (iCat == 2) filters.Add("total_beds > 0 AND total_beds < 50");
                    else if (iCat == 3) filters.Add("total_beds = 0");
                }

                if (!string.IsNullOrWhiteSpace(DataType))
                    filters.Add($"sector_type LIKE '{DataType}'");

                if (!string.IsNullOrWhiteSpace(orgType))
                    filters.Add($"HCE_Cat_Type LIKE '{orgType}'");

                if (!string.IsNullOrWhiteSpace(Councile))
                    filters.Add($"councils LIKE '{Councile}'");

                // Bed range
                if (!string.IsNullOrWhiteSpace(From) || !string.IsNullOrWhiteSpace(To))
                {
                    if (!string.IsNullOrEmpty(From) && string.IsNullOrEmpty(To))
                        filters.Add($"total_beds >= {From}");
                    else if (string.IsNullOrEmpty(From) && !string.IsNullOrEmpty(To))
                        filters.Add($"total_beds <= {To}");
                    else
                        filters.Add($"total_beds BETWEEN {From} AND {To}");
                }

                if (!string.IsNullOrWhiteSpace(Lvs))
                    filters.Add($"CategoryFromLookup = {Lvs}");

                if (!string.IsNullOrWhiteSpace(RegNum))
                    filters.Add($"phcRegistrationNumber LIKE '{RegNum}'");

                if (!string.IsNullOrWhiteSpace(HCEName))
                    filters.Add($"[Name] LIKE '%{HCEName}%'");

                string whereClause = string.Join(" AND ", filters);
                if (!string.IsNullOrEmpty(whereClause))
                    whereClause = " AND " + whereClause;

                // 🧮 Prepare SQL parameters
                DataSet ds = new DataSet();
                List<SqlParameter> param = new List<SqlParameter>();

                if (string.IsNullOrWhiteSpace(Latitude) || string.IsNullOrWhiteSpace(Longitude) || string.IsNullOrWhiteSpace(Distance))
                {
                    // 🧠 Call Census SP
                    param.Add(new SqlParameter("@whereClause", whereClause));
                    ds = _itblMobileUserService.ExcuteSp("[dbo].[proc_GetCensus_PHCData]", param, 1);
                    log.Fatal("proc_GetCensus_PHCData called");
                }
                else
                {
                    // 🧭 Call Nearest Location SP
                    int iDistance = 0;
                    int.TryParse(Distance.Replace("KM", "").Replace("km", "").Trim(), out iDistance);

                    param.Add(new SqlParameter("@lat", Latitude));
                    param.Add(new SqlParameter("@lng", Longitude));
                    param.Add(new SqlParameter("@dis", iDistance));
                    param.Add(new SqlParameter("@strWhere", whereClause));

                    ds = _itblMobileUserService.ExcuteSp("[dbo].[proc_GetNearestLocationByGivenLat_Lng_New]", param, 1);
                    log.Fatal("proc_GetNearestLocationByGivenLat_Lng_New called");
                }

               
                int recordCount = 0;
                if (ds != null && ds.Tables.Count > 0)
                    recordCount = ds.Tables[0].Rows.Count;

                message.MID = recordCount;
                message.MText = "Total Records";

                return Ok(message);
            }
            catch (Exception ex)
            {
                message.MID = 0;
                message.MText = "An error occurred while getting total HCE records.";
                return StatusCode(500, message);
            }
        }
        #endregion





















    }
}
