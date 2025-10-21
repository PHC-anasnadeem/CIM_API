using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class PWSEntities : DbContext
{
    public PWSEntities()
    {
    }

    public PWSEntities(DbContextOptions<PWSEntities> options)
        : base(options)
    {
    }

    public virtual DbSet<APILog> APILogs { get; set; }

    public virtual DbSet<AQCSealingeportsWithFinalID> AQCSealingeportsWithFinalIDs { get; set; }

    public virtual DbSet<AQCUpdateData> AQCUpdateDatas { get; set; }

    public virtual DbSet<AQC_AGGREGATED_FACTS> AQC_AGGREGATED_FACTS { get; set; }

    public virtual DbSet<AQC_AGGREGATED_FACTS_Staging> AQC_AGGREGATED_FACTS_Staging { get; set; }

    public virtual DbSet<AQC_AGGREGATED_FACTS_Temp> AQC_AGGREGATED_FACTS_Temp { get; set; }

    public virtual DbSet<AQC_DASHBOARD_AGGREGATES> AQC_DASHBOARD_AGGREGATES { get; set; }

    public virtual DbSet<AQC_DASHBOARD_AGGREGATES_BKP> AQC_DASHBOARD_AGGREGATES_BKP { get; set; }

    public virtual DbSet<AQC_DASHBOARD_AGGREGATES_Staging> AQC_DASHBOARD_AGGREGATES_Staging { get; set; }

    public virtual DbSet<AQC_DASHBOARD_AGGREGATES_Temp> AQC_DASHBOARD_AGGREGATES_Temp { get; set; }

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

    public virtual DbSet<CensusID> CensusIDs { get; set; }

    public virtual DbSet<CensusUnRegData> CensusUnRegDatas { get; set; }

    public virtual DbSet<Census_DataWithNewUC_Town> Census_DataWithNewUC_Town { get; set; }

    public virtual DbSet<CombinedDistanceMatrix> CombinedDistanceMatrices { get; set; }

    public virtual DbSet<CombinedDistanceMatrix1KM> CombinedDistanceMatrix1KM { get; set; }

    public virtual DbSet<CombinedDistanceMatrixUnregistered250M> CombinedDistanceMatrixUnregistered250M { get; set; }

    public virtual DbSet<Complaint_Update_8FEB2021> Complaint_Update_8FEB2021 { get; set; }

    public virtual DbSet<CompleteCensusData> CompleteCensusDatas { get; set; }

    public virtual DbSet<DashboardUser> DashboardUsers { get; set; }

    public virtual DbSet<EM_SubTitle> EM_SubTitle { get; set; }

    public virtual DbSet<EM_Title> EM_Title { get; set; }

    public virtual DbSet<Error> Errors { get; set; }

    public virtual DbSet<ExecutiveManagement> ExecutiveManagements { get; set; }

    public virtual DbSet<HCEFileReceivedCount> HCEFileReceivedCounts { get; set; }

    public virtual DbSet<HCEFileReceivedCount_Transaction> HCEFileReceivedCount_Transaction { get; set; }

    public virtual DbSet<HCEStatu> HCEStatus { get; set; }

    public virtual DbSet<ImportDataWithOutDuplicateByIshtiaq> ImportDataWithOutDuplicateByIshtiaqs { get; set; }

    public virtual DbSet<ImportDuplicateDataByIshtiaq> ImportDuplicateDataByIshtiaqs { get; set; }

    public virtual DbSet<LAP_BedCapacity_Import_Data> LAP_BedCapacity_Import_Data { get; set; }

    public virtual DbSet<LAP_BuildingPlan_Import_Data> LAP_BuildingPlan_Import_Data { get; set; }

    public virtual DbSet<LAP_Duplicate_Participent> LAP_Duplicate_Participent { get; set; }

    public virtual DbSet<LAP_Equipment_Import_Data> LAP_Equipment_Import_Data { get; set; }

    public virtual DbSet<LAP_External_Validation_Data> LAP_External_Validation_Data { get; set; }

    public virtual DbSet<LAP_HCE_Complaint> LAP_HCE_Complaint { get; set; }

    public virtual DbSet<LAP_HCE_Import_Data> LAP_HCE_Import_Data { get; set; }

    public virtual DbSet<LAP_HCE_Training> LAP_HCE_Training { get; set; }

    public virtual DbSet<LAP_HCSP_Import_Data> LAP_HCSP_Import_Data { get; set; }

    public virtual DbSet<LAP_Machinery_Import_Data> LAP_Machinery_Import_Data { get; set; }

    public virtual DbSet<LAP_Machinery_List> LAP_Machinery_List { get; set; }

    public virtual DbSet<LAP_Management_Import_Data> LAP_Management_Import_Data { get; set; }

    public virtual DbSet<LAP_Medical_Equipment_List> LAP_Medical_Equipment_List { get; set; }

    public virtual DbSet<LAP_Offsite_Data> LAP_Offsite_Data { get; set; }

    public virtual DbSet<LAP_Owner_Import_Data> LAP_Owner_Import_Data { get; set; }

    public virtual DbSet<LAP_Services_Import_Data> LAP_Services_Import_Data { get; set; }

    public virtual DbSet<LAP_Services_List> LAP_Services_List { get; set; }

    public virtual DbSet<LAP_Staff_Import_Data> LAP_Staff_Import_Data { get; set; }

    public virtual DbSet<LAP_Staff_Summery_Data> LAP_Staff_Summery_Data { get; set; }

    public virtual DbSet<LAP_tblLicenseFee> LAP_tblLicenseFee { get; set; }

    public virtual DbSet<LIST1Load_> LIST1Load_ { get; set; }

    public virtual DbSet<LIST2Load_> LIST2Load_ { get; set; }

    public virtual DbSet<LicenseStatu> LicenseStatus { get; set; }

    public virtual DbSet<Licensing_Detail> Licensing_Detail { get; set; }

    public virtual DbSet<Litigation_File_Detail> Litigation_File_Detail { get; set; }

    public virtual DbSet<NewBHUPreAssessment_> NewBHUPreAssessment_ { get; set; }

    public virtual DbSet<PL_Cert_Update_31thDec2021> PL_Cert_Update_31thDec2021 { get; set; }

    public virtual DbSet<PL_Cert_Update_5Jan2022> PL_Cert_Update_5Jan2022 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B1> PL_Cert_Update_7thJan2022_B1 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B2> PL_Cert_Update_7thJan2022_B2 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B3> PL_Cert_Update_7thJan2022_B3 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B4> PL_Cert_Update_7thJan2022_B4 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B5> PL_Cert_Update_7thJan2022_B5 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B6> PL_Cert_Update_7thJan2022_B6 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B7> PL_Cert_Update_7thJan2022_B7 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B8> PL_Cert_Update_7thJan2022_B8 { get; set; }

    public virtual DbSet<PL_Cert_Update_7thJan2022_B9> PL_Cert_Update_7thJan2022_B9 { get; set; }

    public virtual DbSet<PL_Date_Update_7thJan2022_> PL_Date_Update_7thJan2022_ { get; set; }

    public virtual DbSet<PWS_5863> PWS_5863 { get; set; }

    public virtual DbSet<PhcRegistration_Equipment> PhcRegistration_Equipment { get; set; }

    public virtual DbSet<PhcRegistration_Equipment_Transaction> PhcRegistration_Equipment_Transaction { get; set; }

    public virtual DbSet<Pre_Release> Pre_Release { get; set; }

    public virtual DbSet<Public_Private> Public_Private { get; set; }

    public virtual DbSet<QuackClusters_1KM> QuackClusters_1KM { get; set; }

    public virtual DbSet<Quack_Census_2024> Quack_Census_2024 { get; set; }

    public virtual DbSet<QuackeryNature_Web> QuackeryNature_Web { get; set; }

    public virtual DbSet<RG_Cert_Update_31thDec2021> RG_Cert_Update_31thDec2021 { get; set; }

    public virtual DbSet<RG_Cert_Update_5Jan2022> RG_Cert_Update_5Jan2022 { get; set; }

    public virtual DbSet<RG_Date_Update_31thDec2021> RG_Date_Update_31thDec2021 { get; set; }

    public virtual DbSet<RL_Cert_Update_31thDec2021> RL_Cert_Update_31thDec2021 { get; set; }

    public virtual DbSet<RL_Certificate_Status_Update_4thFeb2021_> RL_Certificate_Status_Update_4thFeb2021_ { get; set; }

    public virtual DbSet<RL_Certificate_Status_Update_6thSep2021> RL_Certificate_Status_Update_6thSep2021 { get; set; }

    public virtual DbSet<RL_Certificate_Status_Update_7thJan2021> RL_Certificate_Status_Update_7thJan2021 { get; set; }

    public virtual DbSet<RL_Certificate_Update_4FEB2021> RL_Certificate_Update_4FEB2021 { get; set; }

    public virtual DbSet<RL_Certificate_Update_4FEB2021_> RL_Certificate_Update_4FEB2021_ { get; set; }

    public virtual DbSet<ReG_Date_Update_4thJan2022> ReG_Date_Update_4thJan2022 { get; set; }

    public virtual DbSet<Reg_Cert_Update_3rdJan2022> Reg_Cert_Update_3rdJan2022 { get; set; }

    public virtual DbSet<Reg_Cert_Update_7thJan2022> Reg_Cert_Update_7thJan2022 { get; set; }

    public virtual DbSet<Reg_Cert_Update_7thJan2022_> Reg_Cert_Update_7thJan2022_ { get; set; }

    public virtual DbSet<Reg_Date_Update_3rdJan2022> Reg_Date_Update_3rdJan2022 { get; set; }

    public virtual DbSet<Reg_Date_Update_7thJan2022__> Reg_Date_Update_7thJan2022__ { get; set; }

    public virtual DbSet<Regional_Office> Regional_Office { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SearchType> SearchTypes { get; set; }

    public virtual DbSet<Sheet1_> Sheet1_ { get; set; }

    public virtual DbSet<TBL_GetCensusAllData_TEST> TBL_GetCensusAllData_TEST { get; set; }

    public virtual DbSet<TEMP_2024_222> TEMP_2024_222 { get; set; }

    public virtual DbSet<TEMP_PKID> TEMP_PKID { get; set; }

    public virtual DbSet<TestByAsim> TestByAsims { get; set; }

    public virtual DbSet<TransactionLog> TransactionLogs { get; set; }

    public virtual DbSet<UnRegPointToPointDistanceMatrixAll> UnRegPointToPointDistanceMatrixAlls { get; set; }

    public virtual DbSet<UnregisterClusters_250M> UnregisterClusters_250M { get; set; }

    public virtual DbSet<UploadImage> UploadImages { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VerifiedfromFinance_old> VerifiedfromFinance_old { get; set; }

    public virtual DbSet<VerifyByFinance> VerifyByFinances { get; set; }

    public virtual DbSet<aaaaa> aaaaas { get; set; }

    public virtual DbSet<cmpt_ref_status> cmpt_ref_status { get; set; }

    public virtual DbSet<db_growth_rate> db_growth_rate { get; set; }

    public virtual DbSet<db_growth_rate_detail> db_growth_rate_detail { get; set; }

    public virtual DbSet<job_ins_db_gr_error> job_ins_db_gr_error { get; set; }

    public virtual DbSet<latestStatu> latestStatus { get; set; }

    public virtual DbSet<regnofromjavedsb> regnofromjavedsbs { get; set; }

    public virtual DbSet<sqlmapoutput> sqlmapoutputs { get; set; }

    public virtual DbSet<tbBHUInfo_ResidenceStatus> tbBHUInfo_ResidenceStatus { get; set; }

    public virtual DbSet<tbTHQ_DHQInfo_MedicalEquipment> tbTHQ_DHQInfo_MedicalEquipment { get; set; }

    public virtual DbSet<tbTHQ_DHQInfo_NonMedicalEquipment> tbTHQ_DHQInfo_NonMedicalEquipment { get; set; }

    public virtual DbSet<tbTHQ_DHQInfo_StaffResidence> tbTHQ_DHQInfo_StaffResidence { get; set; }

    public virtual DbSet<tblAQCAGGREGATEDFACTS_LOG> tblAQCAGGREGATEDFACTS_LOG { get; set; }

    public virtual DbSet<tblAQCBulkUpload_LOG> tblAQCBulkUpload_LOG { get; set; }

    public virtual DbSet<tblAQCClosedSealedForCOO> tblAQCClosedSealedForCOOs { get; set; }

    public virtual DbSet<tblAQCDailyActivityReport> tblAQCDailyActivityReports { get; set; }

    public virtual DbSet<tblAQCDailyReportForCOO> tblAQCDailyReportForCOOs { get; set; }

    public virtual DbSet<tblAQCDisposalReport> tblAQCDisposalReports { get; set; }

    public virtual DbSet<tblAQCFeedBackActionLookUp> tblAQCFeedBackActionLookUps { get; set; }

    public virtual DbSet<tblAQCFineCollection> tblAQCFineCollections { get; set; }

    public virtual DbSet<tblAQCFunctionalSealedForCOO> tblAQCFunctionalSealedForCOOs { get; set; }

    public virtual DbSet<tblAQCGeneralFeedBack> tblAQCGeneralFeedBacks { get; set; }

    public virtual DbSet<tblAQCGeneralFeedBack_History> tblAQCGeneralFeedBack_History { get; set; }

    public virtual DbSet<tblAQCMap_LOG> tblAQCMap_LOG { get; set; }

    public virtual DbSet<tblAQCNotSealedForCOO> tblAQCNotSealedForCOOs { get; set; }

    public virtual DbSet<tblAQCReportForCOO> tblAQCReportForCOOs { get; set; }

    public virtual DbSet<tblAQCReportingStatu> tblAQCReportingStatus { get; set; }

    public virtual DbSet<tblAQCTodayDailyReportForCOO> tblAQCTodayDailyReportForCOOs { get; set; }

    public virtual DbSet<tblAQC_Payments> tblAQC_Payments { get; set; }

    public virtual DbSet<tblActionAgainstQuack_Web> tblActionAgainstQuack_Web { get; set; }

    public virtual DbSet<tblActionAgainstQuack_Web_Trans> tblActionAgainstQuack_Web_Trans { get; set; }

    public virtual DbSet<tblArtist_Detail> tblArtist_Detail { get; set; }

    public virtual DbSet<tblArtist_Detail_Backup_1stAug2022> tblArtist_Detail_Backup_1stAug2022 { get; set; }

    public virtual DbSet<tblArtist_Detail_Image> tblArtist_Detail_Image { get; set; }

    public virtual DbSet<tblAttachedScanedDocType> tblAttachedScanedDocTypes { get; set; }

    public virtual DbSet<tblBHUDisposalWasteMode> tblBHUDisposalWasteModes { get; set; }

    public virtual DbSet<tblBHUFacilityOutLook> tblBHUFacilityOutLooks { get; set; }

    public virtual DbSet<tblBHUInfo_DisposalWasteMode> tblBHUInfo_DisposalWasteMode { get; set; }

    public virtual DbSet<tblBHUInfo_FacilityOutLook> tblBHUInfo_FacilityOutLook { get; set; }

    public virtual DbSet<tblBHUInfo_StaffPosition> tblBHUInfo_StaffPosition { get; set; }

    public virtual DbSet<tblBHUInfo_Utility> tblBHUInfo_Utility { get; set; }

    public virtual DbSet<tblBHUInformation> tblBHUInformations { get; set; }

    public virtual DbSet<tblBHUStaffPosition> tblBHUStaffPositions { get; set; }

    public virtual DbSet<tblBHUStaffResidenceStatu> tblBHUStaffResidenceStatus { get; set; }

    public virtual DbSet<tblBHUUtility> tblBHUUtilities { get; set; }

    public virtual DbSet<tblBOCCommunicationParty> tblBOCCommunicationParties { get; set; }

    public virtual DbSet<tblBOCCouncilor> tblBOCCouncilors { get; set; }

    public virtual DbSet<tblBOCDecision> tblBOCDecisions { get; set; }

    public virtual DbSet<tblBOCDecisionCommunicated> tblBOCDecisionCommunicateds { get; set; }

    public virtual DbSet<tblBOCDecisionCommunicated_Transaction> tblBOCDecisionCommunicated_Transaction { get; set; }

    public virtual DbSet<tblBOCDecisionDocument> tblBOCDecisionDocuments { get; set; }

    public virtual DbSet<tblBOCDecisionFinalAction> tblBOCDecisionFinalActions { get; set; }

    public virtual DbSet<tblBOCDecisionFinalAction_Transaction> tblBOCDecisionFinalAction_Transaction { get; set; }

    public virtual DbSet<tblBOCDecisionReminder> tblBOCDecisionReminders { get; set; }

    public virtual DbSet<tblBOCDecisionReminder_Transaction> tblBOCDecisionReminder_Transaction { get; set; }

    public virtual DbSet<tblBOCDecision_Transaction> tblBOCDecision_Transaction { get; set; }

    public virtual DbSet<tblBOCFinalAction> tblBOCFinalActions { get; set; }

    public virtual DbSet<tblBOCReferralTo> tblBOCReferralToes { get; set; }

    public virtual DbSet<tblBOCReminderCommunicationMedia> tblBOCReminderCommunicationMedias { get; set; }

    public virtual DbSet<tblBOCReminderTo> tblBOCReminderToes { get; set; }

    public virtual DbSet<tblBOC_Designation> tblBOC_Designation { get; set; }

    public virtual DbSet<tblBoardCommissioner> tblBoardCommissioners { get; set; }

    public virtual DbSet<tblCG_Training> tblCG_Training { get; set; }

    public virtual DbSet<tblCG_Verified_Code_List> tblCG_Verified_Code_List { get; set; }

    public virtual DbSet<tblCallCategory> tblCallCategories { get; set; }

    public virtual DbSet<tblCallRecord> tblCallRecords { get; set; }

    public virtual DbSet<tblCallRecord_Transaction> tblCallRecord_Transaction { get; set; }

    public virtual DbSet<tblCaseLitigation> tblCaseLitigations { get; set; }

    public virtual DbSet<tblCaseLitigationEmail> tblCaseLitigationEmails { get; set; }

    public virtual DbSet<tblCaseLitigationStage> tblCaseLitigationStages { get; set; }

    public virtual DbSet<tblCaseLitigationStage_Transaction> tblCaseLitigationStage_Transaction { get; set; }

    public virtual DbSet<tblCaseLitigation_02Nov2021> tblCaseLitigation_02Nov2021 { get; set; }

    public virtual DbSet<tblCaseLitigation_BKP_02DEC2022> tblCaseLitigation_BKP_02DEC2022 { get; set; }

    public virtual DbSet<tblCaseLitigation_Transaction> tblCaseLitigation_Transaction { get; set; }

    public virtual DbSet<tblCaseStage> tblCaseStages { get; set; }

    public virtual DbSet<tblCaseWorkerReport> tblCaseWorkerReports { get; set; }

    public virtual DbSet<tblCategoryWiseTrainingCount> tblCategoryWiseTrainingCounts { get; set; }

    public virtual DbSet<tblCensusCompleteData> tblCensusCompleteDatas { get; set; }

    public virtual DbSet<tblCensusCompleteData_BKP_15APR2025> tblCensusCompleteData_BKP_15APR2025 { get; set; }

    public virtual DbSet<tblCensusCompleteData_BKP_21Mar2022> tblCensusCompleteData_BKP_21Mar2022 { get; set; }

    public virtual DbSet<tblCensusCompleteData_BKP_24Nov2021> tblCensusCompleteData_BKP_24Nov2021 { get; set; }

    public virtual DbSet<tblCensusCompleteData_BKP_27JAN2025> tblCensusCompleteData_BKP_27JAN2025 { get; set; }

    public virtual DbSet<tblCensusCompleteData_BKP_28FEB2024> tblCensusCompleteData_BKP_28FEB2024 { get; set; }

    public virtual DbSet<tblCensusCompleteData_BKP_28OCT2024> tblCensusCompleteData_BKP_28OCT2024 { get; set; }

    public virtual DbSet<tblCensusCompleteData_History> tblCensusCompleteData_History { get; set; }

    public virtual DbSet<tblCensusCompleteData_Original_08AUG2023> tblCensusCompleteData_Original_08AUG2023 { get; set; }

    public virtual DbSet<tblCensusCompleteData_TEMP_2589> tblCensusCompleteData_TEMP_2589 { get; set; }

    public virtual DbSet<tblCensusCompleteData_TEST> tblCensusCompleteData_TEST { get; set; }

    public virtual DbSet<tblCensusCompleteData_duplicate_ID> tblCensusCompleteData_duplicate_ID { get; set; }

    public virtual DbSet<tblCensusData_2024> tblCensusData_2024 { get; set; }

    public virtual DbSet<tblCollection_Type> tblCollection_Type { get; set; }

    public virtual DbSet<tblComplaint> tblComplaints { get; set; }

    public virtual DbSet<tblComplaintAssessmentSummary> tblComplaintAssessmentSummaries { get; set; }

    public virtual DbSet<tblComplaintCOODashboard> tblComplaintCOODashboards { get; set; }

    public virtual DbSet<tblComplaintLoss> tblComplaintLosses { get; set; }

    public virtual DbSet<tblComplaintRecommendation> tblComplaintRecommendations { get; set; }

    public virtual DbSet<tblComplaintScanDoc> tblComplaintScanDocs { get; set; }

    public virtual DbSet<tblComplaintSource> tblComplaintSources { get; set; }

    public virtual DbSet<tblComplaintSourceInProcess> tblComplaintSourceInProcesses { get; set; }

    public virtual DbSet<tblComplaintStatusReport> tblComplaintStatusReports { get; set; }

    public virtual DbSet<tblComplaintSummary> tblComplaintSummaries { get; set; }

    public virtual DbSet<tblComplaintTransaction> tblComplaintTransactions { get; set; }

    public virtual DbSet<tblComplaint_ConvictionType> tblComplaint_ConvictionType { get; set; }

    public virtual DbSet<tblComplaint_ConvictionTypeDetail> tblComplaint_ConvictionTypeDetail { get; set; }

    public virtual DbSet<tblComplaint_ConvictionTypeDetail_Transaction> tblComplaint_ConvictionTypeDetail_Transaction { get; set; }

    public virtual DbSet<tblComplaint_ConvictionType_Designated> tblComplaint_ConvictionType_Designated { get; set; }

    public virtual DbSet<tblComplaint_Mode_Source> tblComplaint_Mode_Source { get; set; }

    public virtual DbSet<tblComplaint_MultiRec> tblComplaint_MultiRec { get; set; }

    public virtual DbSet<tblComplaint_Nature_of_Harm_Done> tblComplaint_Nature_of_Harm_Done { get; set; }

    public virtual DbSet<tblComplaint_Nature_of_Harm_Done_Detail> tblComplaint_Nature_of_Harm_Done_Detail { get; set; }

    public virtual DbSet<tblComplaint_Nature_of_Harm_Done_Detail_Transaction> tblComplaint_Nature_of_Harm_Done_Detail_Transaction { get; set; }

    public virtual DbSet<tblComplaint_Payments> tblComplaint_Payments { get; set; }

    public virtual DbSet<tblComplaint_Specialty> tblComplaint_Specialty { get; set; }

    public virtual DbSet<tblComplaint_caseReport> tblComplaint_caseReport { get; set; }

    public virtual DbSet<tblComplaint_finalDecision> tblComplaint_finalDecision { get; set; }

    public virtual DbSet<tblComplaint_unRegistered> tblComplaint_unRegistered { get; set; }

    public virtual DbSet<tblComplaints_Lock> tblComplaints_Lock { get; set; }

    public virtual DbSet<tblConfiguration> tblConfigurations { get; set; }

    public virtual DbSet<tblContact> tblContacts { get; set; }

    public virtual DbSet<tblConvictionList1> tblConvictionList1 { get; set; }

    public virtual DbSet<tblCosting_Pricing_PrivateHCE> tblCosting_Pricing_PrivateHCE { get; set; }

    public virtual DbSet<tblCounsel> tblCounsels { get; set; }

    public virtual DbSet<tblCounselWiseCaseLitigationReport> tblCounselWiseCaseLitigationReports { get; set; }

    public virtual DbSet<tblCounselWise_OtherCaseLitigationReport> tblCounselWise_OtherCaseLitigationReport { get; set; }

    public virtual DbSet<tblCourt> tblCourts { get; set; }

    public virtual DbSet<tblCourtWiseCaseLitigationReport> tblCourtWiseCaseLitigationReports { get; set; }

    public virtual DbSet<tblDEOName> tblDEONames { get; set; }

    public virtual DbSet<tblDeRegistrationRequest> tblDeRegistrationRequests { get; set; }

    public virtual DbSet<tblDelayReasons_complaint> tblDelayReasons_complaint { get; set; }

    public virtual DbSet<tblDepartment> tblDepartments { get; set; }

    public virtual DbSet<tblDespatch> tblDespatches { get; set; }

    public virtual DbSet<tblDespatched_Transaction> tblDespatched_Transaction { get; set; }

    public virtual DbSet<tblDirectorate> tblDirectorates { get; set; }

    public virtual DbSet<tblDirectorateWiseCaseLitigationReport> tblDirectorateWiseCaseLitigationReports { get; set; }

    public virtual DbSet<tblDistrictWiseTrainingReport> tblDistrictWiseTrainingReports { get; set; }

    public virtual DbSet<tblDistrictWise_CategoryWiseTrainingReport> tblDistrictWise_CategoryWiseTrainingReport { get; set; }

    public virtual DbSet<tblDistrict_Other> tblDistrict_Other { get; set; }

    public virtual DbSet<tblDistrict_Punjab> tblDistrict_Punjab { get; set; }

    public virtual DbSet<tblDivision_Punjab> tblDivision_Punjab { get; set; }

    public virtual DbSet<tblEduDetail27thJan> tblEduDetail27thJan { get; set; }

    public virtual DbSet<tblExpertOpinion> tblExpertOpinions { get; set; }

    public virtual DbSet<tblExpertPool> tblExpertPools { get; set; }

    public virtual DbSet<tblFacilitator> tblFacilitators { get; set; }

    public virtual DbSet<tblFacilitatorData> tblFacilitatorDatas { get; set; }

    public virtual DbSet<tblFacilitatorMain> tblFacilitatorMains { get; set; }

    public virtual DbSet<tblFederalCouncil> tblFederalCouncils { get; set; }

    public virtual DbSet<tblFieldWorker> tblFieldWorkers { get; set; }

    public virtual DbSet<tblFileEnteredStatu> tblFileEnteredStatus { get; set; }

    public virtual DbSet<tblFileEnteredStatus_Transaction> tblFileEnteredStatus_Transaction { get; set; }

    public virtual DbSet<tblFileUpload> tblFileUploads { get; set; }

    public virtual DbSet<tblFileUpload_Error_Analysis> tblFileUpload_Error_Analysis { get; set; }

    public virtual DbSet<tblFiles_From_Job> tblFiles_From_Job { get; set; }

    public virtual DbSet<tblFineDiscountedBy> tblFineDiscountedBies { get; set; }

    public virtual DbSet<tblFollowUp> tblFollowUps { get; set; }

    public virtual DbSet<tblGenerateSummon> tblGenerateSummons { get; set; }

    public virtual DbSet<tblHCE> tblHCEs { get; set; }

    public virtual DbSet<tblHCEComplaint> tblHCEComplaints { get; set; }

    public virtual DbSet<tblHCEComplaintTransaction> tblHCEComplaintTransactions { get; set; }

    public virtual DbSet<tblHCEMappedWithCensu> tblHCEMappedWithCensus { get; set; }

    public virtual DbSet<tblHCEMappedWithCensus_History> tblHCEMappedWithCensus_History { get; set; }

    public virtual DbSet<tblHCERegistration> tblHCERegistrations { get; set; }

    public virtual DbSet<tblHCERegistration_Transaction> tblHCERegistration_Transaction { get; set; }

    public virtual DbSet<tblHCEType> tblHCETypes { get; set; }

    public virtual DbSet<tblHCE_BedCapacity> tblHCE_BedCapacity { get; set; }

    public virtual DbSet<tblHCE_Category> tblHCE_Category { get; set; }

    public virtual DbSet<tblHCE_LicenseFee> tblHCE_LicenseFee { get; set; }

    public virtual DbSet<tblHCE_Management> tblHCE_Management { get; set; }

    public virtual DbSet<tblHCE_PaymentHistory> tblHCE_PaymentHistory { get; set; }

    public virtual DbSet<tblHCE_Services> tblHCE_Services { get; set; }

    public virtual DbSet<tblHCE_Transaction> tblHCE_Transaction { get; set; }

    public virtual DbSet<tblHCEsPaymentsVerification> tblHCEsPaymentsVerifications { get; set; }

    public virtual DbSet<tblHCSPLegalDecided_PendingCases> tblHCSPLegalDecided_PendingCases { get; set; }

    public virtual DbSet<tblHCSPTrainedCountForCOO> tblHCSPTrainedCountForCOOs { get; set; }

    public virtual DbSet<tblHCSP_Council_Type> tblHCSP_Council_Type { get; set; }

    public virtual DbSet<tblHCSP_Database> tblHCSP_Database { get; set; }

    public virtual DbSet<tblHCSP_Database_19March2021> tblHCSP_Database_19March2021 { get; set; }

    public virtual DbSet<tblHCSP_Database_Transaction> tblHCSP_Database_Transaction { get; set; }

    public virtual DbSet<tblHCSP_Database_Transaction_19March2021> tblHCSP_Database_Transaction_19March2021 { get; set; }

    public virtual DbSet<tblHCSP_FieldWorker> tblHCSP_FieldWorker { get; set; }

    public virtual DbSet<tblHCSP_FieldWorker_Transaction> tblHCSP_FieldWorker_Transaction { get; set; }

    public virtual DbSet<tblHCSP_RRCertIssuedDetail> tblHCSP_RRCertIssuedDetail { get; set; }

    public virtual DbSet<tblHCSP_TraineeContactNumbers> tblHCSP_TraineeContactNumbers { get; set; }

    public virtual DbSet<tblHCSP_Type> tblHCSP_Type { get; set; }

    public virtual DbSet<tblHR_Degree_Title> tblHR_Degree_Title { get; set; }

    public virtual DbSet<tblHSPForReport> tblHSPForReports { get; set; }

    public virtual DbSet<tblHceLogin> tblHceLogins { get; set; }

    public virtual DbSet<tblHce_Offsite> tblHce_Offsite { get; set; }

    public virtual DbSet<tblHce_Staff> tblHce_Staff { get; set; }

    public virtual DbSet<tblHcsp_PreAssessment> tblHcsp_PreAssessment { get; set; }

    public virtual DbSet<tblHcsp_PreAssessment_Practise> tblHcsp_PreAssessment_Practise { get; set; }

    public virtual DbSet<tblHcsp_PreAssessment_Transaction> tblHcsp_PreAssessment_Transaction { get; set; }

    public virtual DbSet<tblHcsp_RegularAssessment> tblHcsp_RegularAssessment { get; set; }

    public virtual DbSet<tblHcsp_RegularAssessment_Transaction> tblHcsp_RegularAssessment_Transaction { get; set; }

    public virtual DbSet<tblHcsp_Training> tblHcsp_Training { get; set; }

    public virtual DbSet<tblHcsp_TrainingDetail> tblHcsp_TrainingDetail { get; set; }

    public virtual DbSet<tblHcsp_TrainingDetail_Transaction> tblHcsp_TrainingDetail_Transaction { get; set; }

    public virtual DbSet<tblHcsp_TrainingMaster> tblHcsp_TrainingMaster { get; set; }

    public virtual DbSet<tblHcsp_TrainingMaster_Transaction> tblHcsp_TrainingMaster_Transaction { get; set; }

    public virtual DbSet<tblHcsp_Training_Transaction> tblHcsp_Training_Transaction { get; set; }

    public virtual DbSet<tblHearingDate28thJan21> tblHearingDate28thJan21 { get; set; }

    public virtual DbSet<tblHearingScheduler> tblHearingSchedulers { get; set; }

    public virtual DbSet<tblHearing_Prosecution> tblHearing_Prosecution { get; set; }

    public virtual DbSet<tblHospital_Charges_Covid19> tblHospital_Charges_Covid19 { get; set; }

    public virtual DbSet<tblImportDistrictGovtData> tblImportDistrictGovtDatas { get; set; }

    public virtual DbSet<tblInspectionSurvayer> tblInspectionSurvayers { get; set; }

    public virtual DbSet<tblInspectionType> tblInspectionTypes { get; set; }

    public virtual DbSet<tblInstrument_Type> tblInstrument_Type { get; set; }

    public virtual DbSet<tblJob> tblJobs { get; set; }

    public virtual DbSet<tblJobApplicantEducation> tblJobApplicantEducations { get; set; }

    public virtual DbSet<tblJobApplicantExperience> tblJobApplicantExperiences { get; set; }

    public virtual DbSet<tblJobApplicantTraining> tblJobApplicantTrainings { get; set; }

    public virtual DbSet<tblJobApplication> tblJobApplications { get; set; }

    public virtual DbSet<tblJobChallanUpload_Detail> tblJobChallanUpload_Detail { get; set; }

    public virtual DbSet<tblJobs_New> tblJobs_New { get; set; }

    public virtual DbSet<tblLegaDirection_Transaction> tblLegaDirection_Transaction { get; set; }

    public virtual DbSet<tblLegalCOODashboard> tblLegalCOODashboards { get; set; }

    public virtual DbSet<tblLegalCaseCategory> tblLegalCaseCategories { get; set; }

    public virtual DbSet<tblLegalCaseDisposalMethod> tblLegalCaseDisposalMethods { get; set; }

    public virtual DbSet<tblLegalDirection> tblLegalDirections { get; set; }

    public virtual DbSet<tblLegalDirectionAlert> tblLegalDirectionAlerts { get; set; }

    public virtual DbSet<tblLegalDirectionAlert_Trans> tblLegalDirectionAlert_Trans { get; set; }

    public virtual DbSet<tblLegalDisposalNature> tblLegalDisposalNatures { get; set; }

    public virtual DbSet<tblLegalInterimRelief> tblLegalInterimReliefs { get; set; }

    public virtual DbSet<tblLegal_Payment_Type> tblLegal_Payment_Type { get; set; }

    public virtual DbSet<tblLegal_Payments> tblLegal_Payments { get; set; }

    public virtual DbSet<tblLegal_Payments_Transaction> tblLegal_Payments_Transaction { get; set; }

    public virtual DbSet<tblLegal_Travel> tblLegal_Travel { get; set; }

    public virtual DbSet<tblLegal_Travel_Transaction> tblLegal_Travel_Transaction { get; set; }

    public virtual DbSet<tblLicenseCOODashboard> tblLicenseCOODashboards { get; set; }

    public virtual DbSet<tblLicenseCOODashboard_OLD> tblLicenseCOODashboard_OLD { get; set; }

    public virtual DbSet<tblLicenseFee> tblLicenseFees { get; set; }

    public virtual DbSet<tblLicenseFee_Transaction> tblLicenseFee_Transaction { get; set; }

    public virtual DbSet<tblLicensePayment> tblLicensePayments { get; set; }

    public virtual DbSet<tblLicensePayments_Transaction> tblLicensePayments_Transaction { get; set; }

    public virtual DbSet<tblLicensePyament_RegNum> tblLicensePyament_RegNum { get; set; }

    public virtual DbSet<tblLicensingAlert> tblLicensingAlerts { get; set; }

    public virtual DbSet<tblLicensingAlerts_Transaction> tblLicensingAlerts_Transaction { get; set; }

    public virtual DbSet<tblLicensingSearchQuery> tblLicensingSearchQueries { get; set; }

    public virtual DbSet<tblLicensingTransaction> tblLicensingTransactions { get; set; }

    public virtual DbSet<tblLicensing_DeRegEmail> tblLicensing_DeRegEmail { get; set; }

    public virtual DbSet<tblLitigation_Counsel_Detail> tblLitigation_Counsel_Detail { get; set; }

    public virtual DbSet<tblLitigation_Counsel_Detail_Transaction> tblLitigation_Counsel_Detail_Transaction { get; set; }

    public virtual DbSet<tblLoginDetail> tblLoginDetails { get; set; }

    public virtual DbSet<tblLoginInfo> tblLoginInfoes { get; set; }

    public virtual DbSet<tblMSDS_Docs_Detail> tblMSDS_Docs_Detail { get; set; }

    public virtual DbSet<tblMSDS_Document_Detail> tblMSDS_Document_Detail { get; set; }

    public virtual DbSet<tblMSDS_Documents_Detail_Old> tblMSDS_Documents_Detail_Old { get; set; }

    public virtual DbSet<tblMSDS_Downloaded_Documents_Detail> tblMSDS_Downloaded_Documents_Detail { get; set; }

    public virtual DbSet<tblMSDS_Request> tblMSDS_Request { get; set; }

    public virtual DbSet<tblMSDS_RequestType> tblMSDS_RequestType { get; set; }

    public virtual DbSet<tblMenu> tblMenus { get; set; }

    public virtual DbSet<tblMessage> tblMessages { get; set; }

    public virtual DbSet<tblMobileActionLookup> tblMobileActionLookups { get; set; }

    public virtual DbSet<tblMobileAppVer> tblMobileAppVers { get; set; }

    public virtual DbSet<tblMobileAppVer_DistrictApp> tblMobileAppVer_DistrictApp { get; set; }

    public virtual DbSet<tblMobileCatTypeCountForCOO> tblMobileCatTypeCountForCOOs { get; set; }

    public virtual DbSet<tblMobileCategoryLookup> tblMobileCategoryLookups { get; set; }

    public virtual DbSet<tblMobileCategoryType> tblMobileCategoryTypes { get; set; }

    public virtual DbSet<tblMobileCurrentStatu> tblMobileCurrentStatus { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource> tblMobileDataProvidedSources { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_03NOV2022> tblMobileDataProvidedSource_BKP_03NOV2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_11APR2022> tblMobileDataProvidedSource_BKP_11APR2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_13MAY2022> tblMobileDataProvidedSource_BKP_13MAY2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_14APR2023> tblMobileDataProvidedSource_BKP_14APR2023 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_16AUG2022> tblMobileDataProvidedSource_BKP_16AUG2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_16MAY2022> tblMobileDataProvidedSource_BKP_16MAY2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_17APR2023> tblMobileDataProvidedSource_BKP_17APR2023 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_17FEB2022> tblMobileDataProvidedSource_BKP_17FEB2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_18Apr2022> tblMobileDataProvidedSource_BKP_18Apr2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_18FEB2022> tblMobileDataProvidedSource_BKP_18FEB2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_20APR2023> tblMobileDataProvidedSource_BKP_20APR2023 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_21Feb2022> tblMobileDataProvidedSource_BKP_21Feb2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_22FEB2022> tblMobileDataProvidedSource_BKP_22FEB2022 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_28FEB2023> tblMobileDataProvidedSource_BKP_28FEB2023 { get; set; }

    public virtual DbSet<tblMobileDataProvidedSource_BKP_31Jan2022> tblMobileDataProvidedSource_BKP_31Jan2022 { get; set; }

    public virtual DbSet<tblMobileDataUploadMode> tblMobileDataUploadModes { get; set; }

    public virtual DbSet<tblMobileDistance> tblMobileDistances { get; set; }

    public virtual DbSet<tblMobileFieldOfficersSealRepotsReceiving> tblMobileFieldOfficersSealRepotsReceivings { get; set; }

    public virtual DbSet<tblMobileFieldOfficersSealRepotsReceiving_History> tblMobileFieldOfficersSealRepotsReceiving_History { get; set; }

    public virtual DbSet<tblMobileHCEBasicInformationUpdate> tblMobileHCEBasicInformationUpdates { get; set; }

    public virtual DbSet<tblMobileHCEImagesUpload> tblMobileHCEImagesUploads { get; set; }

    public virtual DbSet<tblMobileHCEImagesUpload_BKP_17FEB2022> tblMobileHCEImagesUpload_BKP_17FEB2022 { get; set; }

    public virtual DbSet<tblMobileHCEImagesUpload_BKP_18FEB2022> tblMobileHCEImagesUpload_BKP_18FEB2022 { get; set; }

    public virtual DbSet<tblMobileHCEImagesUpload_BKP_20SEP2022> tblMobileHCEImagesUpload_BKP_20SEP2022 { get; set; }

    public virtual DbSet<tblMobileHCEImagesUpload_BKP_22Dec2021> tblMobileHCEImagesUpload_BKP_22Dec2021 { get; set; }

    public virtual DbSet<tblMobileHCEImagesUpload_BKP_26Oct2023> tblMobileHCEImagesUpload_BKP_26Oct2023 { get; set; }

    public virtual DbSet<tblMobileHCELocationInformation> tblMobileHCELocationInformations { get; set; }

    public virtual DbSet<tblMobileImage> tblMobileImages { get; set; }

    public virtual DbSet<tblMobileImageFTP> tblMobileImageFTPs { get; set; }

    public virtual DbSet<tblMobileImages_BKP_15APR2025> tblMobileImages_BKP_15APR2025 { get; set; }

    public virtual DbSet<tblMobileImages_BKP_30June2022> tblMobileImages_BKP_30June2022 { get; set; }

    public virtual DbSet<tblMobileInspectionImage> tblMobileInspectionImages { get; set; }

    public virtual DbSet<tblMobileQuackCategory> tblMobileQuackCategories { get; set; }

    public virtual DbSet<tblMobileQuackSubCategory> tblMobileQuackSubCategories { get; set; }

    public virtual DbSet<tblMobileRegStatu> tblMobileRegStatus { get; set; }

    public virtual DbSet<tblMobileRole> tblMobileRoles { get; set; }

    public virtual DbSet<tblMobileSealedForCOO> tblMobileSealedForCOOs { get; set; }

    public virtual DbSet<tblMobileSubCategoryLookup> tblMobileSubCategoryLookups { get; set; }

    public virtual DbSet<tblMobileTeam> tblMobileTeams { get; set; }

    public virtual DbSet<tblMobileTeam_BKP_06NOV2023> tblMobileTeam_BKP_06NOV2023 { get; set; }

    public virtual DbSet<tblMobileTeam_BKP_14Jun2022> tblMobileTeam_BKP_14Jun2022 { get; set; }

    public virtual DbSet<tblMobileTeam_BKP_18FEB2022> tblMobileTeam_BKP_18FEB2022 { get; set; }

    public virtual DbSet<tblMobileTeam_BKP_20SEP2022> tblMobileTeam_BKP_20SEP2022 { get; set; }

    public virtual DbSet<tblMobileTeam_BKP_27NOV023> tblMobileTeam_BKP_27NOV023 { get; set; }

    public virtual DbSet<tblMobileTeam_BKP_28FEB2023> tblMobileTeam_BKP_28FEB2023 { get; set; }

    public virtual DbSet<tblMobileUser> tblMobileUsers { get; set; }

    public virtual DbSet<tblMobileUserRole> tblMobileUserRoles { get; set; }

    public virtual DbSet<tblMobileUser_District> tblMobileUser_District { get; set; }

    public virtual DbSet<tblMobileUser_District_BKP_28OCT2022> tblMobileUser_District_BKP_28OCT2022 { get; set; }

    public virtual DbSet<tblMobileUser_District_TEST> tblMobileUser_District_TEST { get; set; }

    public virtual DbSet<tblMobileUsers_BKP_10FEB2022> tblMobileUsers_BKP_10FEB2022 { get; set; }

    public virtual DbSet<tblMobileUsers_BKP_14Mar2022> tblMobileUsers_BKP_14Mar2022 { get; set; }

    public virtual DbSet<tblMobileUsers_BKP_17JAN2023> tblMobileUsers_BKP_17JAN2023 { get; set; }

    public virtual DbSet<tblMobileUsers_BKP_24Mar2022> tblMobileUsers_BKP_24Mar2022 { get; set; }

    public virtual DbSet<tblMobileUsers_BKP_25May2022> tblMobileUsers_BKP_25May2022 { get; set; }

    public virtual DbSet<tblMobileUsers_BKP_28OCT2022> tblMobileUsers_BKP_28OCT2022 { get; set; }

    public virtual DbSet<tblMobileUsers_BKP_29May2024> tblMobileUsers_BKP_29May2024 { get; set; }

    public virtual DbSet<tblMobileUsers_Log> tblMobileUsers_Log { get; set; }

    public virtual DbSet<tblMobile_Quack_Cluster_half_KM> tblMobile_Quack_Cluster_half_KM { get; set; }

    public virtual DbSet<tblMobile_UnRegistered_Cluster_250M> tblMobile_UnRegistered_Cluster_250M { get; set; }

    public virtual DbSet<tblModule> tblModules { get; set; }

    public virtual DbSet<tblMonitoringTransaction> tblMonitoringTransactions { get; set; }

    public virtual DbSet<tblNewsCategory> tblNewsCategories { get; set; }

    public virtual DbSet<tblNewsDocArchiveDetail> tblNewsDocArchiveDetails { get; set; }

    public virtual DbSet<tblNewsDocArchiveDetail_Trans> tblNewsDocArchiveDetail_Trans { get; set; }

    public virtual DbSet<tblNewsDocArchiveMaster> tblNewsDocArchiveMasters { get; set; }

    public virtual DbSet<tblNewsDocArchiveMaster_Trans> tblNewsDocArchiveMaster_Trans { get; set; }

    public virtual DbSet<tblNewsEvent> tblNewsEvents { get; set; }

    public virtual DbSet<tblNewsEventYear> tblNewsEventYears { get; set; }

    public virtual DbSet<tblNewsEventsDetail> tblNewsEventsDetails { get; set; }

    public virtual DbSet<tblNewsEventsMonth> tblNewsEventsMonths { get; set; }

    public virtual DbSet<tblNewsEvents_Images> tblNewsEvents_Images { get; set; }

    public virtual DbSet<tblNewsSource> tblNewsSources { get; set; }

    public virtual DbSet<tblNewsSubCategory> tblNewsSubCategories { get; set; }

    public virtual DbSet<tblOrgType> tblOrgTypes { get; set; }

    public virtual DbSet<tblOrg_Type> tblOrg_Type { get; set; }

    public virtual DbSet<tblOrg_Type_backup> tblOrg_Type_backup { get; set; }

    public virtual DbSet<tblOrg_Type_newscheme> tblOrg_Type_newscheme { get; set; }

    public virtual DbSet<tblPHCPaymentBank> tblPHCPaymentBanks { get; set; }

    public virtual DbSet<tblPayment_Detail> tblPayment_Detail { get; set; }

    public virtual DbSet<tblPayment_Detail_Transaction> tblPayment_Detail_Transaction { get; set; }

    public virtual DbSet<tblPhcLicenseType_SubType> tblPhcLicenseType_SubType { get; set; }

    public virtual DbSet<tblPhcRegistration_Machinery> tblPhcRegistration_Machinery { get; set; }

    public virtual DbSet<tblPhcRegistration_Machinery_Transaction> tblPhcRegistration_Machinery_Transaction { get; set; }

    public virtual DbSet<tblPhoneCallsFinalId> tblPhoneCallsFinalIds { get; set; }

    public virtual DbSet<tblPhoneCalls_Web> tblPhoneCalls_Web { get; set; }

    public virtual DbSet<tblPress_Release> tblPress_Release { get; set; }

    public virtual DbSet<tblProvisionalApplicationTransaction> tblProvisionalApplicationTransactions { get; set; }

    public virtual DbSet<tblPublic_Private> tblPublic_Private { get; set; }

    public virtual DbSet<tblPublic_Type_Facilitator> tblPublic_Type_Facilitator { get; set; }

    public virtual DbSet<tblQuackActionType> tblQuackActionTypes { get; set; }

    public virtual DbSet<tblQuackDeSealedRequest_Web> tblQuackDeSealedRequest_Web { get; set; }

    public virtual DbSet<tblQuackDeSealedRequest_Web_Transaction> tblQuackDeSealedRequest_Web_Transaction { get; set; }

    public virtual DbSet<tblQuackRegister> tblQuackRegisters { get; set; }

    public virtual DbSet<tblQuackRegister_Transaction> tblQuackRegister_Transaction { get; set; }

    public virtual DbSet<tblQuackSealedRegister> tblQuackSealedRegisters { get; set; }

    public virtual DbSet<tblQuackSealedRegisterTotal> tblQuackSealedRegisterTotals { get; set; }

    public virtual DbSet<tblQuackSealedRegisterTotal_History> tblQuackSealedRegisterTotal_History { get; set; }

    public virtual DbSet<tblQuackSealedRegister_Transaction> tblQuackSealedRegister_Transaction { get; set; }

    public virtual DbSet<tblQuackSealed_Web> tblQuackSealed_Web { get; set; }

    public virtual DbSet<tblQuackSealed_Web_Transaction> tblQuackSealed_Web_Transaction { get; set; }

    public virtual DbSet<tblQuackSource> tblQuackSources { get; set; }

    public virtual DbSet<tblQuackSource_Transaction> tblQuackSource_Transaction { get; set; }

    public virtual DbSet<tblQuackeryNature_Web> tblQuackeryNature_Web { get; set; }

    public virtual DbSet<tblQuackeryNature_Web_Transaction> tblQuackeryNature_Web_Transaction { get; set; }

    public virtual DbSet<tblReceived> tblReceiveds { get; set; }

    public virtual DbSet<tblReceived_Transaction> tblReceived_Transaction { get; set; }

    public virtual DbSet<tblRegRequestFromMobileApp> tblRegRequestFromMobileApps { get; set; }

    public virtual DbSet<tblReg_MachineryList> tblReg_MachineryList { get; set; }

    public virtual DbSet<tblReg_MedicalEquipment> tblReg_MedicalEquipment { get; set; }

    public virtual DbSet<tblReg_MedicalStaff> tblReg_MedicalStaff { get; set; }

    public virtual DbSet<tblReg_ServicesList> tblReg_ServicesList { get; set; }

    public virtual DbSet<tblRegistration_ServicesProvided> tblRegistration_ServicesProvided { get; set; }

    public virtual DbSet<tblRegistration_ServicesProvidedDetail> tblRegistration_ServicesProvidedDetail { get; set; }

    public virtual DbSet<tblRegistration_ServicesProvidedDetail_Transanction> tblRegistration_ServicesProvidedDetail_Transanction { get; set; }

    public virtual DbSet<tblRegistration_ServicesProvided_Transanction> tblRegistration_ServicesProvided_Transanction { get; set; }

    public virtual DbSet<tblReport> tblReports { get; set; }

    public virtual DbSet<tblReportCategory> tblReportCategories { get; set; }

    public virtual DbSet<tblReportsURL> tblReportsURLs { get; set; }

    public virtual DbSet<tblRequestForReg_DeReg_From_PHC_Prod> tblRequestForReg_DeReg_From_PHC_Prod { get; set; }

    public virtual DbSet<tblSpeciality> tblSpecialities { get; set; }

    public virtual DbSet<tblStaffDetail> tblStaffDetails { get; set; }

    public virtual DbSet<tblStaffDetail_Transanction> tblStaffDetail_Transanction { get; set; }

    public virtual DbSet<tblStaffSummary> tblStaffSummaries { get; set; }

    public virtual DbSet<tblStaffSummary_Transaction> tblStaffSummary_Transaction { get; set; }

    public virtual DbSet<tblStageWiseCaseLitigationReport> tblStageWiseCaseLitigationReports { get; set; }

    public virtual DbSet<tblStatu> tblStatus { get; set; }

    public virtual DbSet<tblStatusOfComplaint> tblStatusOfComplaints { get; set; }

    public virtual DbSet<tblStatusOfComplaintsForWebSite> tblStatusOfComplaintsForWebSites { get; set; }

    public virtual DbSet<tblStatusOfComplianceForReport> tblStatusOfComplianceForReports { get; set; }

    public virtual DbSet<tblStatus_Licensing> tblStatus_Licensing { get; set; }

    public virtual DbSet<tblTHQ_DHQAlliedInstitute> tblTHQ_DHQAlliedInstitute { get; set; }

    public virtual DbSet<tblTHQ_DHQDisposalWasteMode> tblTHQ_DHQDisposalWasteMode { get; set; }

    public virtual DbSet<tblTHQ_DHQFacilityOutLook> tblTHQ_DHQFacilityOutLook { get; set; }

    public virtual DbSet<tblTHQ_DHQHumanResource> tblTHQ_DHQHumanResource { get; set; }

    public virtual DbSet<tblTHQ_DHQInfo_AlliedInstitute> tblTHQ_DHQInfo_AlliedInstitute { get; set; }

    public virtual DbSet<tblTHQ_DHQInfo_DisposalWasteMode> tblTHQ_DHQInfo_DisposalWasteMode { get; set; }

    public virtual DbSet<tblTHQ_DHQInfo_FacilityOutLook> tblTHQ_DHQInfo_FacilityOutLook { get; set; }

    public virtual DbSet<tblTHQ_DHQInfo_HumanResource> tblTHQ_DHQInfo_HumanResource { get; set; }

    public virtual DbSet<tblTHQ_DHQInfo_Utility> tblTHQ_DHQInfo_Utility { get; set; }

    public virtual DbSet<tblTHQ_DHQInformation> tblTHQ_DHQInformation { get; set; }

    public virtual DbSet<tblTHQ_DHQMedicalEquipment> tblTHQ_DHQMedicalEquipment { get; set; }

    public virtual DbSet<tblTHQ_DHQNonMedicalEquipment> tblTHQ_DHQNonMedicalEquipment { get; set; }

    public virtual DbSet<tblTHQ_DHQStaffResidence> tblTHQ_DHQStaffResidence { get; set; }

    public virtual DbSet<tblTHQ_DHQUtility> tblTHQ_DHQUtility { get; set; }

    public virtual DbSet<tblTehsil> tblTehsils { get; set; }

    public virtual DbSet<tblTender> tblTenders { get; set; }

    public virtual DbSet<tblTender_Transaction> tblTender_Transaction { get; set; }

    public virtual DbSet<tblTitle> tblTitles { get; set; }

    public virtual DbSet<tblTraineeType> tblTraineeTypes { get; set; }

    public virtual DbSet<tblTrainingCategory> tblTrainingCategories { get; set; }

    public virtual DbSet<tblTrainingCountForCOO> tblTrainingCountForCOOs { get; set; }

    public virtual DbSet<tblTrainingForWebSite> tblTrainingForWebSites { get; set; }

    public virtual DbSet<tblTrainingMaster_backup> tblTrainingMaster_backup { get; set; }

    public virtual DbSet<tblTrainingType> tblTrainingTypes { get; set; }

    public virtual DbSet<tblUnRegisteredComplaintsCount> tblUnRegisteredComplaintsCounts { get; set; }

    public virtual DbSet<tblUpdateRegLevel1> tblUpdateRegLevel1 { get; set; }

    public virtual DbSet<tblUpdateRegLevel2> tblUpdateRegLevel2 { get; set; }

    public virtual DbSet<tblUserOrganizationType> tblUserOrganizationTypes { get; set; }

    public virtual DbSet<tblVenue> tblVenues { get; set; }

    public virtual DbSet<tblVideoGallery> tblVideoGalleries { get; set; }

    public virtual DbSet<tblWebSiteMarquee> tblWebSiteMarquees { get; set; }

    public virtual DbSet<tbl_CensusMapPWS> tbl_CensusMapPWS { get; set; }

    public virtual DbSet<tbl_Census_hce_address> tbl_Census_hce_address { get; set; }

    public virtual DbSet<tbl_HCETraining_temp> tbl_HCETraining_temp { get; set; }

    public virtual DbSet<tbl_UnRegHCEFromCensusSendThroughMobile> tbl_UnRegHCEFromCensusSendThroughMobile { get; set; }

    public virtual DbSet<tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021> tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021 { get; set; }

    public virtual DbSet<tbl_UnRegHCEFromCensusSendThroughMobile_BKP_18Apr2022> tbl_UnRegHCEFromCensusSendThroughMobile_BKP_18Apr2022 { get; set; }

    public virtual DbSet<tbl_hce_address_census> tbl_hce_address_census { get; set; }

    public virtual DbSet<tblcomplaint_multipleFollowUP> tblcomplaint_multipleFollowUP { get; set; }

    public virtual DbSet<tblcomplaint_multipleHCE> tblcomplaint_multipleHCE { get; set; }

    public virtual DbSet<tblcomplaints_17june19> tblcomplaints_17june19 { get; set; }

    public virtual DbSet<tblmobileteam_BKP21FEB2022> tblmobileteam_BKP21FEB2022 { get; set; }

    public virtual DbSet<tblmobileteam_BKP22FEB2022> tblmobileteam_BKP22FEB2022 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_10MAY2022> tblmobileteam_BKP_10MAY2022 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_11APR2023> tblmobileteam_BKP_11APR2023 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_14FEB2023> tblmobileteam_BKP_14FEB2023 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_14Mar2022> tblmobileteam_BKP_14Mar2022 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_17MAY2022> tblmobileteam_BKP_17MAY2022 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_19JULY2022> tblmobileteam_BKP_19JULY2022 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_20Dec2021> tblmobileteam_BKP_20Dec2021 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_23AUG2022> tblmobileteam_BKP_23AUG2022 { get; set; }

    public virtual DbSet<tblmobileteam_BKP_9May2022> tblmobileteam_BKP_9May2022 { get; set; }

    public virtual DbSet<tblphcRegNumIsDeleted> tblphcRegNumIsDeleteds { get; set; }

    public virtual DbSet<tblphcRegNumNotDeleted> tblphcRegNumNotDeleteds { get; set; }

    public virtual DbSet<vw_Caseworker_Name> vw_Caseworker_Name { get; set; }

    public virtual DbSet<vw_GellAllComplaints_forLicensing> vw_GellAllComplaints_forLicensing { get; set; }

    public virtual DbSet<vw_GetAQCGeneralFeedBack> vw_GetAQCGeneralFeedBack { get; set; }

    public virtual DbSet<vw_GetAggregatedPlanTeamWiseActionCounts> vw_GetAggregatedPlanTeamWiseActionCounts { get; set; }

    public virtual DbSet<vw_GetAggregatedPlan_TeamWiseCounts> vw_GetAggregatedPlan_TeamWiseCounts { get; set; }

    public virtual DbSet<vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019> vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019 { get; set; }

    public virtual DbSet<vw_GetAggregatedPlan_TeamWiseCounts_BKP_03APR2024> vw_GetAggregatedPlan_TeamWiseCounts_BKP_03APR2024 { get; set; }

    public virtual DbSet<vw_GetAggregatedPlan_TeamWiseCounts_LNA> vw_GetAggregatedPlan_TeamWiseCounts_LNA { get; set; }

    public virtual DbSet<vw_GetAllAQCDataForCOODashBoard> vw_GetAllAQCDataForCOODashBoard { get; set; }

    public virtual DbSet<vw_GetAllActionWithUser> vw_GetAllActionWithUser { get; set; }

    public virtual DbSet<vw_GetAllCaseLitigation> vw_GetAllCaseLitigation { get; set; }

    public virtual DbSet<vw_GetAllCaseLitigationDetail> vw_GetAllCaseLitigationDetail { get; set; }

    public virtual DbSet<vw_GetAllCensusData> vw_GetAllCensusData { get; set; }

    public virtual DbSet<vw_GetAllCensusDataForSearchInNewApp> vw_GetAllCensusDataForSearchInNewApp { get; set; }

    public virtual DbSet<vw_GetAllCensusDataForSearchInNewAppFinal> vw_GetAllCensusDataForSearchInNewAppFinal { get; set; }

    public virtual DbSet<vw_GetAllComplaints> vw_GetAllComplaints { get; set; }

    public virtual DbSet<vw_GetAllComplaintsForWebSite> vw_GetAllComplaintsForWebSite { get; set; }

    public virtual DbSet<vw_GetAllComplaints_BocDecision> vw_GetAllComplaints_BocDecision { get; set; }

    public virtual DbSet<vw_GetAllComplaints_OtherCase> vw_GetAllComplaints_OtherCase { get; set; }

    public virtual DbSet<vw_GetAllDistrictGovtFieldOfficers> vw_GetAllDistrictGovtFieldOfficers { get; set; }

    public virtual DbSet<vw_GetAllDocumentArchive> vw_GetAllDocumentArchive { get; set; }

    public virtual DbSet<vw_GetAllExecutiveManagement> vw_GetAllExecutiveManagement { get; set; }

    public virtual DbSet<vw_GetAllFieldWorksData> vw_GetAllFieldWorksData { get; set; }

    public virtual DbSet<vw_GetAllHCEUpdateLocationByInspection> vw_GetAllHCEUpdateLocationByInspection { get; set; }

    public virtual DbSet<vw_GetAllHcspDatabase> vw_GetAllHcspDatabase { get; set; }

    public virtual DbSet<vw_GetAllHcspDatabase_BKP_20FEB2023> vw_GetAllHcspDatabase_BKP_20FEB2023 { get; set; }

    public virtual DbSet<vw_GetAllHcspDatabase_OtherCase> vw_GetAllHcspDatabase_OtherCase { get; set; }

    public virtual DbSet<vw_GetAllInspectionBasicInfo_Location> vw_GetAllInspectionBasicInfo_Location { get; set; }

    public virtual DbSet<vw_GetAllModule_File_Detail> vw_GetAllModule_File_Detail { get; set; }

    public virtual DbSet<vw_GetAllQuackSealedRegister> vw_GetAllQuackSealedRegister { get; set; }

    public virtual DbSet<vw_GetAllQuackSealedRegister_OtherCase> vw_GetAllQuackSealedRegister_OtherCase { get; set; }

    public virtual DbSet<vw_GetAllQuackSealedRegistered> vw_GetAllQuackSealedRegistered { get; set; }

    public virtual DbSet<vw_GetAllQuacksForLAP> vw_GetAllQuacksForLAP { get; set; }

    public virtual DbSet<vw_GetAllRegWithStaffDetail> vw_GetAllRegWithStaffDetail { get; set; }

    public virtual DbSet<vw_GetAllRoleWiseUser> vw_GetAllRoleWiseUser { get; set; }

    public virtual DbSet<vw_GetAllUnRegisterDataFromCensus> vw_GetAllUnRegisterDataFromCensus { get; set; }

    public virtual DbSet<vw_GetAllUnRegisterDataFromCensus_Old> vw_GetAllUnRegisterDataFromCensus_Old { get; set; }

    public virtual DbSet<vw_GetAllVideoGallery> vw_GetAllVideoGallery { get; set; }

    public virtual DbSet<vw_GetAll_HCEs_Notice_Detail> vw_GetAll_HCEs_Notice_Detail { get; set; }

    public virtual DbSet<vw_GetAll_MSDS_Docs_Downloaded_Count> vw_GetAll_MSDS_Docs_Downloaded_Count { get; set; }

    public virtual DbSet<vw_GetCaseFilesAgainstFinalID> vw_GetCaseFilesAgainstFinalID { get; set; }

    public virtual DbSet<vw_GetCensusAllData> vw_GetCensusAllData { get; set; }

    public virtual DbSet<vw_GetCensusAllData_BKP_05AUG2022> vw_GetCensusAllData_BKP_05AUG2022 { get; set; }

    public virtual DbSet<vw_GetCensusAllData_BKP_14FEB2024> vw_GetCensusAllData_BKP_14FEB2024 { get; set; }

    public virtual DbSet<vw_GetCensusAllData_BKP_16MAY2025> vw_GetCensusAllData_BKP_16MAY2025 { get; set; }

    public virtual DbSet<vw_GetCensusAllData_BKP_18May2022> vw_GetCensusAllData_BKP_18May2022 { get; set; }

    public virtual DbSet<vw_GetCensusAllData_BKP_22FEB2024> vw_GetCensusAllData_BKP_22FEB2024 { get; set; }

    public virtual DbSet<vw_GetCensusAllData_BKP_28June2022> vw_GetCensusAllData_BKP_28June2022 { get; set; }

    public virtual DbSet<vw_GetCensusAllData_NEW> vw_GetCensusAllData_NEW { get; set; }

    public virtual DbSet<vw_GetCensusAllData_TEST> vw_GetCensusAllData_TEST { get; set; }

    public virtual DbSet<vw_GetCensusDataForLicensing> vw_GetCensusDataForLicensing { get; set; }

    public virtual DbSet<vw_GetCensusQuacks> vw_GetCensusQuacks { get; set; }

    public virtual DbSet<vw_GetCensusUpDateData> vw_GetCensusUpDateData { get; set; }

    public virtual DbSet<vw_GetCensusUpDateData_BKP_14MAY2024> vw_GetCensusUpDateData_BKP_14MAY2024 { get; set; }

    public virtual DbSet<vw_GetCensus_HistoryAllData> vw_GetCensus_HistoryAllData { get; set; }

    public virtual DbSet<vw_GetCensus_History_PHC_Data> vw_GetCensus_History_PHC_Data { get; set; }

    public virtual DbSet<vw_GetCensus_PHC_Data> vw_GetCensus_PHC_Data { get; set; }

    public virtual DbSet<vw_GetCensus_PHC_Data_Mobile> vw_GetCensus_PHC_Data_Mobile { get; set; }

    public virtual DbSet<vw_GetCensus_PHC_Data_NEW> vw_GetCensus_PHC_Data_NEW { get; set; }

    public virtual DbSet<vw_GetCensus_PHC_Data_Old> vw_GetCensus_PHC_Data_Old { get; set; }

    public virtual DbSet<vw_GetCensus_PhoneCallAllData> vw_GetCensus_PhoneCallAllData { get; set; }

    public virtual DbSet<vw_GetDataFromCensusForNewApp> vw_GetDataFromCensusForNewApp { get; set; }

    public virtual DbSet<vw_GetExecutiveManagement_Regional> vw_GetExecutiveManagement_Regional { get; set; }

    public virtual DbSet<vw_GetFinalIDWithMultipleRegNo> vw_GetFinalIDWithMultipleRegNo { get; set; }

    public virtual DbSet<vw_GetHCEPaymentsVerifiedByFinance> vw_GetHCEPaymentsVerifiedByFinance { get; set; }

    public virtual DbSet<vw_GetLatestPhoneCallStatus> vw_GetLatestPhoneCallStatus { get; set; }

    public virtual DbSet<vw_GetLatestVisitStatus> vw_GetLatestVisitStatus { get; set; }

    public virtual DbSet<vw_GetLegalConselWiseStats> vw_GetLegalConselWiseStats { get; set; }

    public virtual DbSet<vw_GetMobileLatestHCEBasicInfo_Location> vw_GetMobileLatestHCEBasicInfo_Location { get; set; }

    public virtual DbSet<vw_GetPHC_CensusCombineData> vw_GetPHC_CensusCombineData { get; set; }

    public virtual DbSet<vw_GetPHC_CensusCombineData_25jan2018> vw_GetPHC_CensusCombineData_25jan2018 { get; set; }

    public virtual DbSet<vw_GetPatientComplaintForLAP> vw_GetPatientComplaintForLAP { get; set; }

    public virtual DbSet<vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA> vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA { get; set; }

    public virtual DbSet<vw_Legal_Complaint_List> vw_Legal_Complaint_List { get; set; }

    public virtual DbSet<vw_LicensingFieldVisits> vw_LicensingFieldVisits { get; set; }

    public virtual DbSet<vw_PhoneCall> vw_PhoneCall { get; set; }

    public virtual DbSet<vw_Print_PaymentChallan> vw_Print_PaymentChallan { get; set; }

    public virtual DbSet<vw_Print_PaymentChallan_Licensing> vw_Print_PaymentChallan_Licensing { get; set; }

    public virtual DbSet<vw_Print_PaymentChallan_old> vw_Print_PaymentChallan_old { get; set; }

    public virtual DbSet<vw_Search_Challan> vw_Search_Challan { get; set; }

    public virtual DbSet<vw_TestMobileUser> vw_TestMobileUser { get; set; }

    public virtual DbSet<vw_WeeklyHearingCount> vw_WeeklyHearingCount { get; set; }

    public virtual DbSet<vw_WeeklyHearingScheduling> vw_WeeklyHearingScheduling { get; set; }

    public virtual DbSet<vw_complaints_basic_info> vw_complaints_basic_info { get; set; }

    public virtual DbSet<vw_lics_data> vw_lics_data { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=WSS;Database=PHCDB;User Id=sa;Password=Superadmin786;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AQC_DASHBOARD_AGGREGATES>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_DASHBOARD_AGGREGATES");
        });

        modelBuilder.Entity<AQC_DASHBOARD_AGGREGATES_BKP>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<AQC_DASHBOARD_AGGREGATES_Staging>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<CensusID>(entity =>
        {
            entity.HasKey(e => e.pkid).HasName("PK__CensusID__40A64C0BF72EEAF5");
        });

        modelBuilder.Entity<CensusUnRegData>(entity =>
        {
            entity.Property(e => e.UnReg_ID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<CombinedDistanceMatrix>(entity =>
        {
            entity.HasIndex(e => e.FinalID1, "INDEX1_POINT1").IsClustered();
        });

        modelBuilder.Entity<CombinedDistanceMatrix1KM>(entity =>
        {
            entity.HasIndex(e => e.FinalID1, "PointIdex").IsClustered();
        });

        modelBuilder.Entity<EM_SubTitle>(entity =>
        {
            entity.HasKey(e => e.EM_SubTitleID).HasFillFactor(80);
        });

        modelBuilder.Entity<EM_Title>(entity =>
        {
            entity.HasKey(e => e.EM_TitleID).HasFillFactor(80);
        });

        modelBuilder.Entity<ExecutiveManagement>(entity =>
        {
            entity.HasKey(e => e.EM_ID).HasFillFactor(80);
        });

        modelBuilder.Entity<LAP_BuildingPlan_Import_Data>(entity =>
        {
            entity.Property(e => e.hce_recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<LAP_Owner_Import_Data>(entity =>
        {
            entity.Property(e => e.hce_recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<LAP_tblLicenseFee>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Litigation_File_Detail>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<PhcRegistration_Equipment>(entity =>
        {
            entity.HasKey(e => e.EquipmentID).HasFillFactor(80);
        });

        modelBuilder.Entity<QuackClusters_1KM>(entity =>
        {
            entity.HasIndex(e => e.FinalID, "POINTINDEX").IsClustered();

            entity.Property(e => e.Tehsil).IsFixedLength();
            entity.Property(e => e.district).IsFixedLength();
        });

        modelBuilder.Entity<Regional_Office>(entity =>
        {
            entity.HasKey(e => e.Regional_OfficeID).HasFillFactor(80);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(e => e.RoleOID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<TEMP_PKID>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<TransactionLog>(entity =>
        {
            entity.HasKey(e => e.TransactionLog_Seq).HasName("PK_TransactionLog_TransactionLog_Seq");
        });

        modelBuilder.Entity<UnregisterClusters_250M>(entity =>
        {
            entity.HasIndex(e => e.FinalID, "POINTINDEX").IsClustered();

            entity.Property(e => e.Tehsil).IsFixedLength();
            entity.Property(e => e.district).IsFixedLength();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.UserOID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<db_growth_rate>(entity =>
        {
            entity.HasKey(e => e.growth_rate_id).HasName("PK_growth_rate_id");
        });

        modelBuilder.Entity<db_growth_rate_detail>(entity =>
        {
            entity.HasKey(e => e.growth_rate_detail_id).HasName("PK_growth_rate_detail_id");

            entity.HasOne(d => d.growth_rate).WithMany(p => p.db_growth_rate_detail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_db_growth_rate_growth_rate_detail");
        });

        modelBuilder.Entity<job_ins_db_gr_error>(entity =>
        {
            entity.Property(e => e.jb_error_id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<sqlmapoutput>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__sqlmapou__3213E83F3C45B9A1");
        });

        modelBuilder.Entity<tbTHQ_DHQInfo_MedicalEquipment>(entity =>
        {
            entity.HasOne(d => d.THQ_DHQInfo).WithMany(p => p.tbTHQ_DHQInfo_MedicalEquipment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbTHQ_DHQInfo_MedicalEquipment_tblTHQ_DHQInformation");

            entity.HasOne(d => d.THQ_DHQMedicalEquipment).WithMany(p => p.tbTHQ_DHQInfo_MedicalEquipment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbTHQ_DHQInfo_MedicalEquipment_tblTHQ_DHQMedicalEquipment");
        });

        modelBuilder.Entity<tbTHQ_DHQInfo_NonMedicalEquipment>(entity =>
        {
            entity.HasOne(d => d.THQ_DHQInfo).WithMany(p => p.tbTHQ_DHQInfo_NonMedicalEquipment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbTHQ_DHQInfo_NonMedicalEquipment_tblTHQ_DHQInformation");

            entity.HasOne(d => d.THQ_DHQNonMedicalEquipment).WithMany(p => p.tbTHQ_DHQInfo_NonMedicalEquipment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbTHQ_DHQInfo_NonMedicalEquipment_tblTHQ_DHQNonMedicalEquipment");
        });

        modelBuilder.Entity<tbTHQ_DHQInfo_StaffResidence>(entity =>
        {
            entity.HasOne(d => d.THQ_DHQInfo).WithMany(p => p.tbTHQ_DHQInfo_StaffResidence)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbTHQ_DHQInfo_StaffResidence_tblTHQ_DHQInformation");

            entity.HasOne(d => d.THQ_DHQStaffResidence).WithMany(p => p.tbTHQ_DHQInfo_StaffResidence)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbTHQ_DHQInfo_StaffResidence_tblTHQ_DHQStaffResidence");
        });

        modelBuilder.Entity<tblAQCClosedSealedForCOO>(entity =>
        {
            entity.HasKey(e => e.ID).HasName("PK_tblClosedSealedFromAQCForCOO");
        });

        modelBuilder.Entity<tblAQCDisposalReport>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblAQCFineCollection>(entity =>
        {
            entity.HasKey(e => e.AQCFineCollection_PKID).IsClustered(false);
        });

        modelBuilder.Entity<tblAQCFunctionalSealedForCOO>(entity =>
        {
            entity.HasKey(e => e.ID).HasName("PK_tblFunctionalSealedFromAQCForCOO");
        });

        modelBuilder.Entity<tblAQCGeneralFeedBack>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblAQCNotSealedForCOO>(entity =>
        {
            entity.HasKey(e => e.ID).HasName("PK_tblNotSealedFromAQCForCOO");
        });

        modelBuilder.Entity<tblAQCReportingStatu>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblAQC_Payments>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isVerified).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblArtist_Detail>(entity =>
        {
            entity.Property(e => e.created_Date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.is_Active).HasDefaultValue(true);
            entity.Property(e => e.is_Signed).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblArtist_Detail_Backup_1stAug2022>(entity =>
        {
            entity.Property(e => e.reciD).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblArtist_Detail_Image>(entity =>
        {
            entity.Property(e => e.created_Date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblBOCCommunicationParty>(entity =>
        {
            entity.HasKey(e => e.PartyID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblBOCCouncilor>(entity =>
        {
            entity.HasKey(e => e.CouncilorID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblBOCDecision>(entity =>
        {
            entity.HasKey(e => e.BOCDecisionID).HasFillFactor(80);

            entity.HasOne(d => d.LitigationCouncilor).WithMany(p => p.tblBOCDecisions).HasConstraintName("FK_tblBOCDecision_tblBOCCouncilor");
        });

        modelBuilder.Entity<tblBOCDecisionCommunicated>(entity =>
        {
            entity.HasKey(e => e.BOCDecisionCommunicationID).HasFillFactor(80);

            entity.HasOne(d => d.BOCDecision).WithMany(p => p.tblBOCDecisionCommunicateds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblBOCDecisionCommunicated_tblBOCDecision");

            entity.HasOne(d => d.Party).WithMany(p => p.tblBOCDecisionCommunicateds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblBOCDecisionCommunicated_tblBOCCommunicationParty");
        });

        modelBuilder.Entity<tblBOCDecisionCommunicated_Transaction>(entity =>
        {
            entity.HasKey(e => e.BOCDecisionCommunicationID_Trans).HasFillFactor(80);
        });

        modelBuilder.Entity<tblBOCDecisionDocument>(entity =>
        {
            entity.HasKey(e => e.ID).HasName("PK_tblBOCDecisionImages");
        });

        modelBuilder.Entity<tblBOCDecisionFinalAction>(entity =>
        {
            entity.HasKey(e => e.BOCDescisionFinalActionID)
                .HasName("PK_tblBOCDecisionFialAction")
                .HasFillFactor(80);

            entity.Property(e => e.isImplemented).HasDefaultValue(false);

            entity.HasOne(d => d.BOCDecision).WithMany(p => p.tblBOCDecisionFinalActions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblBOCDecisionFinalAction_tblBOCDecision");

            entity.HasOne(d => d.FinalAction).WithMany(p => p.tblBOCDecisionFinalActions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblBOCDecisionFialAction_tblBOCFinalAction");

            entity.HasOne(d => d.ReferralTo).WithMany(p => p.tblBOCDecisionFinalActions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblBOCDecisionFialAction_tblBOCReferralTo");
        });

        modelBuilder.Entity<tblBOCDecisionFinalAction_Transaction>(entity =>
        {
            entity.HasKey(e => e.BOCDescisionFinalActionID_Trans)
                .HasName("PK_tblBOCDecisionFialAction_Transaction")
                .HasFillFactor(80);
        });

        modelBuilder.Entity<tblBOCDecisionReminder>(entity =>
        {
            entity.HasKey(e => e.BOCDecisionReminderID)
                .HasName("PK_tblBOCDecisionReminder_1")
                .HasFillFactor(80);

            entity.HasOne(d => d.BOCDecision).WithMany(p => p.tblBOCDecisionReminders).HasConstraintName("FK_tblBOCDecisionReminder_tblBOCDecision");

            entity.HasOne(d => d.ReminderCommunicationMedia).WithMany(p => p.tblBOCDecisionReminders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblBOCDecisionReminder_tblBOCReminderCommunicationMedia");

            entity.HasOne(d => d.ReminderTo).WithMany(p => p.tblBOCDecisionReminders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblBOCDecisionReminder_tblBOCReminderTo");
        });

        modelBuilder.Entity<tblBOCDecisionReminder_Transaction>(entity =>
        {
            entity.HasKey(e => e.BOCDecisionReminderID_Trans).HasFillFactor(80);
        });

        modelBuilder.Entity<tblBOCDecision_Transaction>(entity =>
        {
            entity.HasKey(e => e.BOCDecisionID_Trans).HasFillFactor(80);
        });

        modelBuilder.Entity<tblBOCReminderCommunicationMedia>(entity =>
        {
            entity.HasKey(e => e.ReminderCommunicationMediaID).HasName("PK_tblBOCDecisionReminderCommunication");
        });

        modelBuilder.Entity<tblBOCReminderTo>(entity =>
        {
            entity.HasKey(e => e.ReminderToID).HasName("PK_tblBOCDecisionReminder");
        });

        modelBuilder.Entity<tblCallCategory>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCallRecord>(entity =>
        {
            entity.Property(e => e.bedStrength).HasDefaultValue(0);
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCallRecord_Transaction>(entity =>
        {
            entity.Property(e => e.Transaction_Date).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblCaseLitigation>(entity =>
        {
            entity.Property(e => e.isDirectionalAlertCount).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblCaseLitigationEmail>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.PKLitigationEmailID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCaseLitigation_02Nov2021>(entity =>
        {
            entity.Property(e => e.CaseLitigationID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCaseLitigation_BKP_02DEC2022>(entity =>
        {
            entity.Property(e => e.CaseLitigationID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData>(entity =>
        {
            entity.HasKey(e => e.ID_PK).IsClustered(false);

            entity.HasIndex(e => new { e.ID_PK, e.sector_type, e.is_reg_council, e.is_reg_with_phc }, "ClusteredIndex-20201028-115015")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.Created_Date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isSealedBy).HasDefaultValue(1);
            entity.Property(e => e.is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblCensusCompleteData_BKP_15APR2025>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_BKP_21Mar2022>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_BKP_24Nov2021>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_BKP_27JAN2025>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_BKP_28FEB2024>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_BKP_28OCT2024>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_History>(entity =>
        {
            entity.HasKey(e => e.ID_PK).HasName("pk_tblCensusCompleteData_History_ID_PK");
        });

        modelBuilder.Entity<tblCensusCompleteData_Original_08AUG2023>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_TEMP_2589>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_TEST>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusCompleteData_duplicate_ID>(entity =>
        {
            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblCensusData_2024>(entity =>
        {
            entity.Property(e => e.id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblComplaint>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_InsertUpdate_Complaints_Complaint"));

            entity.Property(e => e.ComplaintFileDate).HasDefaultValueSql("(NULL)");
            entity.Property(e => e.ComplaintScope).HasDefaultValue("NotDefined");
            entity.Property(e => e.NatureofComplaint).HasDefaultValueSql("(NULL)");
            entity.Property(e => e.PatientSex).HasDefaultValue("Male");
            entity.Property(e => e.isComplaintmadetoHCE).HasDefaultValue("Yes");
            entity.Property(e => e.isComplaintmadetoOther).HasDefaultValue("No");
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
            entity.Property(e => e.isPatientAlive).HasDefaultValue(true);
            entity.Property(e => e.isPatientDisabled).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblComplaintAssessmentSummary>(entity =>
        {
            entity.Property(e => e.complaintRiskRating).HasDefaultValue("A-Required Urgent Attention");
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblComplaintRecommendation>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblComplaintScanDoc>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblComplaintSource>(entity =>
        {
            entity.HasKey(e => e.PKComplaintSourceID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblComplaintTransaction>(entity =>
        {
            entity.HasKey(e => e.Transaction_ID).HasFillFactor(80);

            entity.Property(e => e.Transaction_Date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblComplaint_MultiRec>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblComplaint_Payments>(entity =>
        {
            entity.Property(e => e.isVerified).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblComplaint_Specialty>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblComplaint_caseReport>(entity =>
        {
            entity.HasKey(e => e.caseReport_recID).HasName("PK_tblComplaint_FinalDecision");

            entity.Property(e => e.editedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblComplaint_finalDecision>(entity =>
        {
            entity.HasKey(e => e.decision_recID)
                .HasName("PK_tblComplaint_finalDecision_1")
                .HasFillFactor(80);

            entity.Property(e => e.editedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblComplaint_unRegistered>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblComplaints_Lock>(entity =>
        {
            entity.HasKey(e => e.recID)
                .HasName("PK_tblComplaints_Transaction")
                .HasFillFactor(80);
        });

        modelBuilder.Entity<tblContact>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblCounselWiseCaseLitigationReport>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblCounselWise_OtherCaseLitigationReport>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblCourtWiseCaseLitigationReport>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblDeRegistrationRequest>(entity =>
        {
            entity.Property(e => e.isDeRegistered).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblDespatch>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblDespatched_Transaction>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblDirectorateWiseCaseLitigationReport>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblDistrict_Other>(entity =>
        {
            entity.Property(e => e.Is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblDivision_Punjab>(entity =>
        {
            entity.HasKey(e => e.DivisionID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblExpertOpinion>(entity =>
        {
            entity.Property(e => e.editedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblExpertPool>(entity =>
        {
            entity.Property(e => e.Module).HasDefaultValueSql("(NULL)");
        });

        modelBuilder.Entity<tblFileUpload>(entity =>
        {
            entity.Property(e => e.dsDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblFollowUp>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblGenerateSummon>(entity =>
        {
            entity.Property(e => e.SummonGeneratedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblHCE>(entity =>
        {
            entity.Property(e => e.ApplicationType).HasDefaultValue("Provisional License");
            entity.Property(e => e.Inspectorverified).HasDefaultValue(false);
            entity.Property(e => e.bedFemale_Emergency).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_IntensiveCare).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Medical).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Neonatal).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Opt).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Other).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Surgical).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Emergency).HasDefaultValue(0);
            entity.Property(e => e.bedMale_IntensiveCare).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Medical).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Neonatal).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Opt).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Other).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Surgical).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Emergency).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_IntensiveCare).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Medical).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Neonatal).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Opt).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Other).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Surgical).HasDefaultValue(0);
            entity.Property(e => e.editedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.hceAvailableBuildingPlan).HasDefaultValue("Complete");
            entity.Property(e => e.hceBedCapacity_recID).HasDefaultValue(0);
            entity.Property(e => e.hceBedFemaleTotal).HasDefaultValue(0);
            entity.Property(e => e.hceBedGrandTotal).HasDefaultValue(0);
            entity.Property(e => e.hceBedMaleTotal).HasDefaultValue(0);
            entity.Property(e => e.hceBedUnisexTotal).HasDefaultValue(0);
            entity.Property(e => e.hceIsOwnedbyAnotherOrg).HasDefaultValue("No");
            entity.Property(e => e.hceIsRemodlingIn5yr).HasDefaultValue("No");
            entity.Property(e => e.hceLicenseID).HasDefaultValue(0);
            entity.Property(e => e.hceManagement_recID).HasDefaultValue(0);
            entity.Property(e => e.hceOwnerContactPersonHold).HasDefaultValue("Operations");
            entity.Property(e => e.hceType).HasDefaultValue("Non-Teaching Healthcare Establishment");
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
            entity.Property(e => e.is_Integrated).HasDefaultValue(false);
            entity.Property(e => e.offsiteBedCapacity1).HasDefaultValue(0);
            entity.Property(e => e.offsiteBedCapacity2).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblHCEComplaint>(entity =>
        {
            entity.HasKey(e => e.HCEcomplaint_recID).HasFillFactor(80);

            entity.ToTable(tb => tb.HasTrigger("trg_InsertUpdate_HCE_Complaints_Complaint"));

            entity.Property(e => e.isDeleted).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblHCEComplaintTransaction>(entity =>
        {
            entity.HasKey(e => e.Transaction_ID).HasFillFactor(80);

            entity.Property(e => e.Transaction_Date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblHCEMappedWithCensu>(entity =>
        {
            entity.ToTable(tb =>
                {
                    tb.HasTrigger("tr_tblHCEMappedWithCensus_History");
                    tb.HasTrigger("trg_UpdateisQuackToAgg_HCE_Summary");
                });

            entity.Property(e => e.MappedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModuleID).HasDefaultValue(2);
            entity.Property(e => e.isActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<tblHCEMappedWithCensus_History>(entity =>
        {
            entity.Property(e => e.MappedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModuleID).HasDefaultValue(2);
            entity.Property(e => e.isActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<tblHCERegistration>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
            entity.Property(e => e.isLicense_Fee_Submit).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblHCERegistration_Transaction>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblHCEType>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblHCE_BedCapacity>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblHCE_Category>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblHCE_LicenseFee>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblHCE_Management>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.MedicalDir_Status).HasDefaultValue("Intern");
            entity.Property(e => e.MedicalDir_isInchargeofOtherOrg).HasDefaultValue("No");
            entity.Property(e => e.ceo_CurrentStatus).HasDefaultValue("Permanent");
            entity.Property(e => e.ceo_isCeoInchargeOfotherOrg).HasDefaultValue("No");
            entity.Property(e => e.editedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblHCE_PaymentHistory>(entity =>
        {
            entity.HasKey(e => e.hcePaymentID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblHCE_Transaction>(entity =>
        {
            entity.Property(e => e.ApplicationType).HasDefaultValue("Provisional License");
            entity.Property(e => e.Inspectorverified).HasDefaultValue(false);
            entity.Property(e => e.bedFemale_Emergency).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_IntensiveCare).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Medical).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Neonatal).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Opt).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Other).HasDefaultValue(0);
            entity.Property(e => e.bedFemale_Surgical).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Emergency).HasDefaultValue(0);
            entity.Property(e => e.bedMale_IntensiveCare).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Medical).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Neonatal).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Opt).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Other).HasDefaultValue(0);
            entity.Property(e => e.bedMale_Surgical).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Emergency).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_IntensiveCare).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Medical).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Neonatal).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Opt).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Other).HasDefaultValue(0);
            entity.Property(e => e.bedUnisex_Surgical).HasDefaultValue(0);
            entity.Property(e => e.editedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.hceAvailableBuildingPlan).HasDefaultValue("Complete");
            entity.Property(e => e.hceBedCapacity_recID).HasDefaultValue(0);
            entity.Property(e => e.hceBedFemaleTotal).HasDefaultValue(0);
            entity.Property(e => e.hceBedGrandTotal).HasDefaultValue(0);
            entity.Property(e => e.hceBedMaleTotal).HasDefaultValue(0);
            entity.Property(e => e.hceBedUnisexTotal).HasDefaultValue(0);
            entity.Property(e => e.hceIsOwnedbyAnotherOrg).HasDefaultValue("No");
            entity.Property(e => e.hceIsRemodlingIn5yr).HasDefaultValue("No");
            entity.Property(e => e.hceLicenseID).HasDefaultValue(0);
            entity.Property(e => e.hceManagement_recID).HasDefaultValue(0);
            entity.Property(e => e.hceOwnerContactPersonHold).HasDefaultValue("Operations");
            entity.Property(e => e.hceType).HasDefaultValue("Non-Teaching Healthcare Establishment");
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
            entity.Property(e => e.is_Integrated).HasDefaultValue(false);
            entity.Property(e => e.offsiteBedCapacity1).HasDefaultValue(0);
            entity.Property(e => e.offsiteBedCapacity2).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblHCSPTrainedCountForCOO>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblHCSP_Database>(entity =>
        {
            entity.HasKey(e => e.Hcp_recID)
                .HasName("PK_tblHCSP_Database_n_1")
                .HasFillFactor(80);

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("trg_CopyHCEToAgg_HCE_Summary");
                    tb.HasTrigger("trg_InspectionHCEUpdate");
                });

            entity.Property(e => e.UnReg_Census).HasDefaultValue(0);
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
            entity.Property(e => e.is_HCSP_Currently_Working).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblHCSP_Database_19March2021>(entity =>
        {
            entity.Property(e => e.Hcp_recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblHCSP_Database_Transaction>(entity =>
        {
            entity.Property(e => e.isFromComplaint).HasDefaultValue(false);
            entity.Property(e => e.isFromQuackRegister).HasDefaultValue(false);
            entity.Property(e => e.isFromQuackSealedRegister).HasDefaultValue(false);
            entity.Property(e => e.is_HCSP_Currently_Working).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblHCSP_Database_Transaction_19March2021>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblHCSP_FieldWorker_Transaction>(entity =>
        {
            entity.HasKey(e => e.WorkerFieldTransactionID).HasName("PK_tblWorkerFieldTransaction");
        });

        modelBuilder.Entity<tblHCSP_RRCertIssuedDetail>(entity =>
        {
            entity.HasKey(e => e.RRCertIssued_ID).HasName("PK_tblLicensingRRCertIssuedDetail");
        });

        modelBuilder.Entity<tblHR_Degree_Title>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblHceLogin>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblHce_Offsite>(entity =>
        {
            entity.HasKey(e => e.hceOffsite_recID).HasFillFactor(80);

            entity.Property(e => e.OffsiteHceName1).IsFixedLength();
            entity.Property(e => e.OffsiteHceName2).IsFixedLength();
        });

        modelBuilder.Entity<tblHce_Staff>(entity =>
        {
            entity.Property(e => e.FT_AlliedHealth).HasDefaultValue(0);
            entity.Property(e => e.FT_BoardMembership).HasDefaultValue(0);
            entity.Property(e => e.FT_Consultant).HasDefaultValue(0);
            entity.Property(e => e.FT_HouseOfficer).HasDefaultValue(0);
            entity.Property(e => e.FT_LHV).HasDefaultValue(0);
            entity.Property(e => e.FT_Management).HasDefaultValue(0);
            entity.Property(e => e.FT_MedicalOfficer).HasDefaultValue(0);
            entity.Property(e => e.FT_Medical_Surgical).HasDefaultValue(0);
            entity.Property(e => e.FT_Midwives).HasDefaultValue(0);
            entity.Property(e => e.FT_Nursing).HasDefaultValue(0);
            entity.Property(e => e.FT_Other).HasDefaultValue(0);
            entity.Property(e => e.FT_PG_Student_Resident).HasDefaultValue(0);
            entity.Property(e => e.FT_Pharmacy).HasDefaultValue(0);
            entity.Property(e => e.FT_Physiotherapist).HasDefaultValue(0);
            entity.Property(e => e.FT_Receptionist).HasDefaultValue(0);
            entity.Property(e => e.FT_SupportServices).HasDefaultValue(0);
            entity.Property(e => e.FT_Technicians).HasDefaultValue(0);
            entity.Property(e => e.FT_assPhysiotherapy).HasDefaultValue(0);
            entity.Property(e => e.FT_healthAide).HasDefaultValue(0);
            entity.Property(e => e.FT_labTechnicians).HasDefaultValue(0);
            entity.Property(e => e.FT_occcupationalTherapist).HasDefaultValue(0);
            entity.Property(e => e.FT_speechTherapist).HasDefaultValue(0);
            entity.Property(e => e.FT_volunteers).HasDefaultValue(0);
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PT_AlliedHealth).HasDefaultValue(0);
            entity.Property(e => e.PT_BoardMembership).HasDefaultValue(0);
            entity.Property(e => e.PT_Consultant).HasDefaultValue(0);
            entity.Property(e => e.PT_HouseOfficer).HasDefaultValue(0);
            entity.Property(e => e.PT_LHV).HasDefaultValue(0);
            entity.Property(e => e.PT_Management).HasDefaultValue(0);
            entity.Property(e => e.PT_MedicalOfficer).HasDefaultValue(0);
            entity.Property(e => e.PT_Medical_Surgical).HasDefaultValue(0);
            entity.Property(e => e.PT_Midwives).HasDefaultValue(0);
            entity.Property(e => e.PT_Nursing).HasDefaultValue(0);
            entity.Property(e => e.PT_Other).HasDefaultValue(0);
            entity.Property(e => e.PT_PG_Student_Resident).HasDefaultValue(0);
            entity.Property(e => e.PT_Pharmacy).HasDefaultValue(0);
            entity.Property(e => e.PT_Physiotherapist).HasDefaultValue(0);
            entity.Property(e => e.PT_Receptionist).HasDefaultValue(0);
            entity.Property(e => e.PT_SupportServices).HasDefaultValue(0);
            entity.Property(e => e.PT_Technicians).HasDefaultValue(0);
            entity.Property(e => e.PT_assPhysiotherapy).HasDefaultValue(0);
            entity.Property(e => e.PT_healthAide).HasDefaultValue(0);
            entity.Property(e => e.PT_labTechnicians).HasDefaultValue(0);
            entity.Property(e => e.PT_occcupationalTherapist).HasDefaultValue(0);
            entity.Property(e => e.PT_speechTherapist).HasDefaultValue(0);
            entity.Property(e => e.PT_volunteers).HasDefaultValue(0);
            entity.Property(e => e.editedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.hceFullTimeStaff).HasDefaultValue(0);
            entity.Property(e => e.hcePartTimeStaff).HasDefaultValue(0);
            entity.Property(e => e.hceStaff_recID).ValueGeneratedOnAdd();
            entity.Property(e => e.hceTotalStaff).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblHcsp_PreAssessment>(entity =>
        {
            entity.HasKey(e => e.PreAssesmentID).HasFillFactor(80);

            entity.ToTable(tb => tb.HasTrigger("trg_update_PreAssessment"));
        });

        modelBuilder.Entity<tblHcsp_PreAssessment_Practise>(entity =>
        {
            entity.HasKey(e => e.PreAssesmentID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblHcsp_PreAssessment_Transaction>(entity =>
        {
            entity.HasKey(e => e.PreAssesmentTransID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblHcsp_RegularAssessment>(entity =>
        {
            entity.HasKey(e => e.RegularAssesmentID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblHcsp_RegularAssessment_Transaction>(entity =>
        {
            entity.HasKey(e => e.RegularAssesmentTransID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblHearingScheduler>(entity =>
        {
            entity.Property(e => e.insertedBy).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.isDone).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblHearing_Prosecution>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDelete).HasDefaultValue(0);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblHospital_Charges_Covid19>(entity =>
        {
            entity.Property(e => e.Inserted_Date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Is_Active).HasDefaultValue(true);
            entity.Property(e => e.Rec_ID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblInstrument_Type>(entity =>
        {
            entity.HasKey(e => e.Instrument_TypeID).HasName("PK_tblInstruument_Type");
        });

        modelBuilder.Entity<tblJob>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isActiveOnWeb).HasDefaultValue(true);
            entity.Property(e => e.isApplyOnline).HasDefaultValue(true);
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblJobApplicantEducation>(entity =>
        {
            entity.HasKey(e => e.recID)
                .HasName("PK_tblApplicantEducation")
                .HasFillFactor(80);

            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblJobApplicantExperience>(entity =>
        {
            entity.HasKey(e => e.recID)
                .HasName("PK_tblJobApplicantExerience")
                .HasFillFactor(80);

            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isCurrently_Employed).HasDefaultValue(false);
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblJobApplicantTraining>(entity =>
        {
            entity.HasKey(e => e.recID).HasName("PK_tblJobApplicantTraining");

            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblJobApplication>(entity =>
        {
            entity.Property(e => e.crimeOrOffence).HasDefaultValue(false);
            entity.Property(e => e.dateOfSubmission).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.declaration).HasDefaultValue(false);
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isAvailable).HasDefaultValue(true);
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.is_E_recruitment).HasDefaultValue(false);
            entity.Property(e => e.majorOperation).HasDefaultValue(false);
            entity.Property(e => e.mental_illness).HasDefaultValue(false);
            entity.Property(e => e.physicalDisability).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
            entity.Property(e => e.tubercluosis).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblJobChallanUpload_Detail>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblJobs_New>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblLegaDirection_Transaction>(entity =>
        {
            entity.Property(e => e.LegalDirectionsID_Trans).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblLegalDirection>(entity =>
        {
            entity.Property(e => e.LegalDirectionsID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblLegal_Payments>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblLicenseCOODashboard>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);

            entity.Property(e => e.ID).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblLicenseCOODashboard_OLD>(entity =>
        {
            entity.Property(e => e.ID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblLicensePayment>(entity =>
        {
            entity.Property(e => e.DepartmentID).HasDefaultValue(2);
            entity.Property(e => e.isFinanceVerified).HasDefaultValue(false);
            entity.Property(e => e.isPriorityHigh).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblLicensingAlert>(entity =>
        {
            entity.HasKey(e => e.recID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblLicensingAlerts_Transaction>(entity =>
        {
            entity.HasKey(e => e.recID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblLicensingSearchQuery>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblLicensingTransaction>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isApplicable).HasDefaultValue(true);
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblLicensing_DeRegEmail>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblLoginInfo>(entity =>
        {
            entity.HasKey(e => e.recID).HasFillFactor(80);

            entity.Property(e => e.editedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblMSDS_Docs_Detail>(entity =>
        {
            entity.Property(e => e.Is_Active).HasDefaultValue(true);
            entity.Property(e => e.MSDS_ID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMSDS_Document_Detail>(entity =>
        {
            entity.HasKey(e => e.Document_ID).HasName("PK_Table_1");

            entity.Property(e => e.Is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblMSDS_Documents_Detail_Old>(entity =>
        {
            entity.HasKey(e => e.MSDS_ID).HasName("PK_tblMSDS_Documents_Detail");

            entity.Property(e => e.Is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblMSDS_Request>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.isDownloaded).HasDefaultValue(false);
            entity.Property(e => e.isNewRecord).HasDefaultValue(true);
            entity.Property(e => e.isVerified).HasDefaultValue(2);
        });

        modelBuilder.Entity<tblMSDS_RequestType>(entity =>
        {
            entity.Property(e => e.PKMSDS_RequestTypeID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMessage>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
            entity.Property(e => e.msgReplyID).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_03NOV2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_11APR2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_13MAY2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_14APR2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_16AUG2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_16MAY2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_17APR2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_17FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_18Apr2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_18FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_20APR2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_21Feb2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_22FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_28FEB2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileDataProvidedSource_BKP_31Jan2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileFieldOfficersSealRepotsReceiving>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_tbltblMobileFieldOfficersSealRepotsReceiving");

            entity.ToTable("tblMobileFieldOfficersSealRepotsReceiving", tb => tb.HasTrigger("tr_tblMobileFieldOfficersSealRepotsReceiving_History"));

            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblMobileFieldOfficersSealRepotsReceiving_History>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_tbltblMobileFieldOfficersSealRepotsReceiving_History");
        });

        modelBuilder.Entity<tblMobileHCEBasicInformationUpdate>(entity =>
        {
            entity.HasKey(e => e.recID)
                .HasName("PK_tblHCEBasicInformationUpdateByInspection")
                .HasFillFactor(80);

            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblMobileHCEImagesUpload>(entity =>
        {
            entity.Property(e => e.Date_Time).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.LastUpdatedMode).HasDefaultValue("Mobile");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblMobileHCEImagesUpload_BKP_17FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileHCEImagesUpload_BKP_18FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileHCEImagesUpload_BKP_20SEP2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileHCEImagesUpload_BKP_22Dec2021>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileHCEImagesUpload_BKP_26Oct2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileHCELocationInformation>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_tblHCELocationInformation");

            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblMobileImage>(entity =>
        {
            entity.Property(e => e.LastUpdatedMode).HasDefaultValue("Mobile");
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblMobileImageFTP>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<tblMobileImages_BKP_15APR2025>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileImages_BKP_30June2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileInspectionImage>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblMobileQuackSubCategory>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_tblMobileQuackSubCat");
        });

        modelBuilder.Entity<tblMobileRole>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblMobileSubCategoryLookup>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_tblMobileSuCategoryLookup");
        });

        modelBuilder.Entity<tblMobileTeam>(entity =>
        {
            entity.Property(e => e.is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblMobileTeam_BKP_06NOV2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileTeam_BKP_14Jun2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileTeam_BKP_18FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileTeam_BKP_20SEP2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileTeam_BKP_27NOV023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileTeam_BKP_28FEB2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUser>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_Insert_CIM_Mobile_Users"));

            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isMobile).HasDefaultValue(false);
            entity.Property(e => e.isReadOnly).HasDefaultValue(false);
            entity.Property(e => e.isWeb).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblMobileUserRole>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblMobileUser_District>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblMobileUser_District_BKP_28OCT2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUser_District_TEST>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUsers_BKP_10FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUsers_BKP_14Mar2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUsers_BKP_17JAN2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUsers_BKP_24Mar2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUsers_BKP_25May2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUsers_BKP_28OCT2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUsers_BKP_29May2024>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblMobileUsers_Log>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblMobile_UnRegistered_Cluster_250M>(entity =>
        {
            entity.Property(e => e.Tehsil).IsFixedLength();
            entity.Property(e => e.district).IsFixedLength();
        });

        modelBuilder.Entity<tblMonitoringTransaction>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblNewsDocArchiveDetail_Trans>(entity =>
        {
            entity.HasKey(e => e.NewsDocArchiveDetail_TransID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblNewsDocArchiveMaster_Trans>(entity =>
        {
            entity.HasKey(e => e.NewsDocArchiveMaster_TrnasID).HasName("PK_tblNewsDocArchiveMaster_Trnas");
        });

        modelBuilder.Entity<tblNewsEvent>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblOrg_Type_backup>(entity =>
        {
            entity.Property(e => e.OrgType_ID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblOrg_Type_newscheme>(entity =>
        {
            entity.Property(e => e.PKOrgTypeID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblPayment_Detail>(entity =>
        {
            entity.HasKey(e => e.Payment_DetailID).IsClustered(false);

            entity.Property(e => e.isPost).HasDefaultValue(false);

            entity.HasOne(d => d.Collection_Type).WithMany(p => p.tblPayment_Detail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblPayment_Detail_tblCollection_Type");

            entity.HasOne(d => d.Instrument_Type).WithMany(p => p.tblPayment_Detail).HasConstraintName("FK_tblPayment_Detail_tblInstrument_Type");
        });

        modelBuilder.Entity<tblPhcRegistration_Machinery>(entity =>
        {
            entity.HasKey(e => e.MachineryID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblPhoneCalls_Web>(entity =>
        {
            entity.Property(e => e.Date_Time).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.LastUpdatedMode).HasDefaultValue("Web");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblPress_Release>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblProvisionalApplicationTransaction>(entity =>
        {
            entity.Property(e => e.Transaction_Date).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblPublic_Type_Facilitator>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblQuackRegister>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblQuackSealedRegister>(entity =>
        {
            entity.HasIndex(e => new { e.FinalID, e.quackDistrict, e.quackName, e.quackClincName, e.phcQuackSealedNo }, "ClusteredIndex-20201028-112734").IsClustered();

            entity.Property(e => e.IsWebEnabled).HasDefaultValue(1);
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.isSync).HasDefaultValue(0);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblQuackSource>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblQuackSource_Transaction>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblReceived>(entity =>
        {
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblReceived_Transaction>(entity =>
        {
            entity.Property(e => e.Transaction_Date).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblReg_MachineryList>(entity =>
        {
            entity.HasKey(e => e.Reg_MachineryID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblReg_MedicalEquipment>(entity =>
        {
            entity.HasKey(e => e.Reg_MedicalEquipmentID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblReg_ServicesList>(entity =>
        {
            entity.HasKey(e => e.Reg_ServicesID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblRegistration_ServicesProvided>(entity =>
        {
            entity.HasKey(e => e.ServicesProvidedID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblRegistration_ServicesProvidedDetail>(entity =>
        {
            entity.HasKey(e => e.ServicesProvidedDetailID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblReport>(entity =>
        {
            entity.Property(e => e.DataLimit).HasDefaultValue(false);
            entity.Property(e => e.DefaultPageSize).HasDefaultValue(20);
            entity.Property(e => e.HasChildren).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblReportsURL>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_tbl_Reports")
                .HasFillFactor(80);
        });

        modelBuilder.Entity<tblRequestForReg_DeReg_From_PHC_Prod>(entity =>
        {
            entity.HasKey(e => e.AQC_RequestForReg_DeReg_SEQ).HasName("Pk_tblRequestForReg_DeReg_From_PHC_Prod");

            entity.Property(e => e.FK_AQC_Request_Status_SEQ).HasDefaultValue(0);
        });

        modelBuilder.Entity<tblSpeciality>(entity =>
        {
            entity.HasKey(e => e.recID).HasFillFactor(80);

            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<tblStatu>(entity =>
        {
            entity.HasKey(e => e.recID).HasName("PK_tblStatus_n");
        });

        modelBuilder.Entity<tblStatusOfComplaintsForWebSite>(entity =>
        {
            entity.HasKey(e => e.PKID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblStatusOfComplianceForReport>(entity =>
        {
            entity.HasKey(e => e.ID)
                .HasName("PK_tblStatusOfCompliance")
                .HasFillFactor(80);
        });

        modelBuilder.Entity<tblStatus_Licensing>(entity =>
        {
            entity.HasKey(e => e.recID).HasName("PK_tblStatus_Licensing__");
        });

        modelBuilder.Entity<tblTHQ_DHQInfo_AlliedInstitute>(entity =>
        {
            entity.HasOne(d => d.THQ_DHQAlliedInstitute).WithMany(p => p.tblTHQ_DHQInfo_AlliedInstitute)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_AlliedInstitute_tblTHQ_DHQAlliedInstitute");

            entity.HasOne(d => d.THQ_DHQInfo).WithMany(p => p.tblTHQ_DHQInfo_AlliedInstitute)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_AlliedInstitute_tblTHQ_DHQInformation");
        });

        modelBuilder.Entity<tblTHQ_DHQInfo_DisposalWasteMode>(entity =>
        {
            entity.HasOne(d => d.THQ_DHQDisposalWasteMode).WithMany(p => p.tblTHQ_DHQInfo_DisposalWasteMode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_DisposalWasteMode_tblTHQ_DHQDisposalWasteMode");

            entity.HasOne(d => d.THQ_DHQInfo).WithMany(p => p.tblTHQ_DHQInfo_DisposalWasteMode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_DisposalWasteMode_tblTHQ_DHQInformation");
        });

        modelBuilder.Entity<tblTHQ_DHQInfo_FacilityOutLook>(entity =>
        {
            entity.HasOne(d => d.THQ_DHQFacilityOutLook).WithMany(p => p.tblTHQ_DHQInfo_FacilityOutLook)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_FacilityOutLook_tblTHQ_DHQFacilityOutLook");

            entity.HasOne(d => d.THQ_DHQInfo).WithMany(p => p.tblTHQ_DHQInfo_FacilityOutLook)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_FacilityOutLook_tblTHQ_DHQInformation");
        });

        modelBuilder.Entity<tblTHQ_DHQInfo_HumanResource>(entity =>
        {
            entity.HasOne(d => d.THQ_DHQHumanResource).WithMany(p => p.tblTHQ_DHQInfo_HumanResource)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_HumanResource_tblTHQ_DHQHumanResource");

            entity.HasOne(d => d.THQ_DHQInfo).WithMany(p => p.tblTHQ_DHQInfo_HumanResource)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_HumanResource_tblTHQ_DHQInformation");
        });

        modelBuilder.Entity<tblTHQ_DHQInfo_Utility>(entity =>
        {
            entity.HasOne(d => d.THQ_DHQInfo).WithMany(p => p.tblTHQ_DHQInfo_Utility)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_Utility_tblTHQ_DHQInformation");

            entity.HasOne(d => d.THQ_DHQUtility).WithMany(p => p.tblTHQ_DHQInfo_Utility)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTHQ_DHQInfo_Utility_tblTHQ_DHQUtility");
        });

        modelBuilder.Entity<tblTitle>(entity =>
        {
            entity.Property(e => e.Title).IsFixedLength();
        });

        modelBuilder.Entity<tblTrainingCategory>(entity =>
        {
            entity.HasKey(e => e.PKTrainingCategoryID).HasName("PK_tblTrainingType_Trained");
        });

        modelBuilder.Entity<tblTrainingCountForCOO>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblTrainingForWebSite>(entity =>
        {
            entity.HasKey(e => e.ID).HasFillFactor(80);
        });

        modelBuilder.Entity<tblTrainingMaster_backup>(entity =>
        {
            entity.Property(e => e.TrainingID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblTrainingType>(entity =>
        {
            entity.Property(e => e.isDeleted).HasDefaultValue(true);
        });

        modelBuilder.Entity<tblUnRegisteredComplaintsCount>(entity =>
        {
            entity.Property(e => e.insertedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.isDeleted).HasDefaultValue(0);
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblUpdateRegLevel1>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_tblUpdateRegLevl1");
        });

        modelBuilder.Entity<tblUserOrganizationType>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_tblUserOrgnizationType");

            entity.Property(e => e.EditedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tblVideoGallery>(entity =>
        {
            entity.HasKey(e => e.VideoGalleryID).HasFillFactor(80);

            entity.Property(e => e.isActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<tbl_CensusMapPWS>(entity =>
        {
            entity.Property(e => e.InsertedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<tbl_UnRegHCEFromCensusSendThroughMobile>(entity =>
        {
            entity.Property(e => e.LastUpdatedMode).HasDefaultValue("Mobile");
            entity.Property(e => e.is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021>(entity =>
        {
            entity.Property(e => e.ID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tbl_UnRegHCEFromCensusSendThroughMobile_BKP_18Apr2022>(entity =>
        {
            entity.Property(e => e.ID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tbl_hce_address_census>(entity =>
        {
            entity.HasKey(e => e.PKID).HasName("PK_tbl_hce_address");
        });

        modelBuilder.Entity<tblcomplaint_multipleFollowUP>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblcomplaint_multipleHCE>(entity =>
        {
            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblcomplaints_17june19>(entity =>
        {
            entity.Property(e => e.complaint_recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP21FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP22FEB2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_10MAY2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_11APR2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_14FEB2023>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_14Mar2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_17MAY2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_19JULY2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_20Dec2021>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_23AUG2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<tblmobileteam_BKP_9May2022>(entity =>
        {
            entity.Property(e => e.PKID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<vw_Caseworker_Name>(entity =>
        {
            entity.ToView("vw_Caseworker_Name");
        });

        modelBuilder.Entity<vw_GellAllComplaints_forLicensing>(entity =>
        {
            entity.ToView("vw_GellAllComplaints_forLicensing");
        });

        modelBuilder.Entity<vw_GetAQCGeneralFeedBack>(entity =>
        {
            entity.ToView("vw_GetAQCGeneralFeedBack");
        });

        modelBuilder.Entity<vw_GetAggregatedPlanTeamWiseActionCounts>(entity =>
        {
            entity.ToView("vw_GetAggregatedPlanTeamWiseActionCounts");
        });

        modelBuilder.Entity<vw_GetAggregatedPlan_TeamWiseCounts>(entity =>
        {
            entity.ToView("vw_GetAggregatedPlan_TeamWiseCounts");
        });

        modelBuilder.Entity<vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019>(entity =>
        {
            entity.ToView("vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019");
        });

        modelBuilder.Entity<vw_GetAggregatedPlan_TeamWiseCounts_BKP_03APR2024>(entity =>
        {
            entity.ToView("vw_GetAggregatedPlan_TeamWiseCounts_BKP_03APR2024");
        });

        modelBuilder.Entity<vw_GetAggregatedPlan_TeamWiseCounts_LNA>(entity =>
        {
            entity.ToView("vw_GetAggregatedPlan_TeamWiseCounts_LNA");
        });

        modelBuilder.Entity<vw_GetAllAQCDataForCOODashBoard>(entity =>
        {
            entity.ToView("vw_GetAllAQCDataForCOODashBoard");
        });

        modelBuilder.Entity<vw_GetAllActionWithUser>(entity =>
        {
            entity.ToView("vw_GetAllActionWithUser");
        });

        modelBuilder.Entity<vw_GetAllCaseLitigation>(entity =>
        {
            entity.ToView("vw_GetAllCaseLitigation");
        });

        modelBuilder.Entity<vw_GetAllCaseLitigationDetail>(entity =>
        {
            entity.ToView("vw_GetAllCaseLitigationDetail");
        });

        modelBuilder.Entity<vw_GetAllCensusData>(entity =>
        {
            entity.ToView("vw_GetAllCensusData");
        });

        modelBuilder.Entity<vw_GetAllCensusDataForSearchInNewApp>(entity =>
        {
            entity.ToView("vw_GetAllCensusDataForSearchInNewApp");
        });

        modelBuilder.Entity<vw_GetAllCensusDataForSearchInNewAppFinal>(entity =>
        {
            entity.ToView("vw_GetAllCensusDataForSearchInNewAppFinal");
        });

        modelBuilder.Entity<vw_GetAllComplaints>(entity =>
        {
            entity.ToView("vw_GetAllComplaints");
        });

        modelBuilder.Entity<vw_GetAllComplaintsForWebSite>(entity =>
        {
            entity.ToView("vw_GetAllComplaintsForWebSite");
        });

        modelBuilder.Entity<vw_GetAllComplaints_BocDecision>(entity =>
        {
            entity.ToView("vw_GetAllComplaints_BocDecision");
        });

        modelBuilder.Entity<vw_GetAllComplaints_OtherCase>(entity =>
        {
            entity.ToView("vw_GetAllComplaints_OtherCase");
        });

        modelBuilder.Entity<vw_GetAllDistrictGovtFieldOfficers>(entity =>
        {
            entity.ToView("vw_GetAllDistrictGovtFieldOfficers");
        });

        modelBuilder.Entity<vw_GetAllDocumentArchive>(entity =>
        {
            entity.ToView("vw_GetAllDocumentArchive");
        });

        modelBuilder.Entity<vw_GetAllExecutiveManagement>(entity =>
        {
            entity.ToView("vw_GetAllExecutiveManagement");
        });

        modelBuilder.Entity<vw_GetAllFieldWorksData>(entity =>
        {
            entity.ToView("vw_GetAllFieldWorksData");
        });

        modelBuilder.Entity<vw_GetAllHCEUpdateLocationByInspection>(entity =>
        {
            entity.ToView("vw_GetAllHCEUpdateLocationByInspection");
        });

        modelBuilder.Entity<vw_GetAllHcspDatabase>(entity =>
        {
            entity.ToView("vw_GetAllHcspDatabase");
        });

        modelBuilder.Entity<vw_GetAllHcspDatabase_BKP_20FEB2023>(entity =>
        {
            entity.ToView("vw_GetAllHcspDatabase_BKP_20FEB2023");
        });

        modelBuilder.Entity<vw_GetAllHcspDatabase_OtherCase>(entity =>
        {
            entity.ToView("vw_GetAllHcspDatabase_OtherCase");
        });

        modelBuilder.Entity<vw_GetAllInspectionBasicInfo_Location>(entity =>
        {
            entity.ToView("vw_GetAllInspectionBasicInfo_Location");
        });

        modelBuilder.Entity<vw_GetAllModule_File_Detail>(entity =>
        {
            entity.ToView("vw_GetAllModule_File_Detail");
        });

        modelBuilder.Entity<vw_GetAllQuackSealedRegister>(entity =>
        {
            entity.ToView("vw_GetAllQuackSealedRegister");
        });

        modelBuilder.Entity<vw_GetAllQuackSealedRegister_OtherCase>(entity =>
        {
            entity.ToView("vw_GetAllQuackSealedRegister_OtherCase");
        });

        modelBuilder.Entity<vw_GetAllQuackSealedRegistered>(entity =>
        {
            entity.ToView("vw_GetAllQuackSealedRegistered");

            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<vw_GetAllQuacksForLAP>(entity =>
        {
            entity.ToView("vw_GetAllQuacksForLAP");

            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<vw_GetAllRegWithStaffDetail>(entity =>
        {
            entity.ToView("vw_GetAllRegWithStaffDetail");
        });

        modelBuilder.Entity<vw_GetAllRoleWiseUser>(entity =>
        {
            entity.ToView("vw_GetAllRoleWiseUser");
        });

        modelBuilder.Entity<vw_GetAllUnRegisterDataFromCensus>(entity =>
        {
            entity.ToView("vw_GetAllUnRegisterDataFromCensus");
        });

        modelBuilder.Entity<vw_GetAllUnRegisterDataFromCensus_Old>(entity =>
        {
            entity.ToView("vw_GetAllUnRegisterDataFromCensus_Old");
        });

        modelBuilder.Entity<vw_GetAllVideoGallery>(entity =>
        {
            entity.ToView("vw_GetAllVideoGallery");

            entity.Property(e => e.VideoGalleryID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<vw_GetAll_HCEs_Notice_Detail>(entity =>
        {
            entity.ToView("vw_GetAll_HCEs_Notice_Detail");
        });

        modelBuilder.Entity<vw_GetAll_MSDS_Docs_Downloaded_Count>(entity =>
        {
            entity.ToView("vw_GetAll_MSDS_Docs_Downloaded_Count");
        });

        modelBuilder.Entity<vw_GetCaseFilesAgainstFinalID>(entity =>
        {
            entity.ToView("vw_GetCaseFilesAgainstFinalID");

            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<vw_GetCensusAllData>(entity =>
        {
            entity.ToView("vw_GetCensusAllData");
        });

        modelBuilder.Entity<vw_GetCensusAllData_BKP_05AUG2022>(entity =>
        {
            entity.ToView("vw_GetCensusAllData_BKP_05AUG2022");
        });

        modelBuilder.Entity<vw_GetCensusAllData_BKP_14FEB2024>(entity =>
        {
            entity.ToView("vw_GetCensusAllData_BKP_14FEB2024");
        });

        modelBuilder.Entity<vw_GetCensusAllData_BKP_16MAY2025>(entity =>
        {
            entity.ToView("vw_GetCensusAllData_BKP_16MAY2025");
        });

        modelBuilder.Entity<vw_GetCensusAllData_BKP_18May2022>(entity =>
        {
            entity.ToView("vw_GetCensusAllData_BKP_18May2022");
        });

        modelBuilder.Entity<vw_GetCensusAllData_BKP_22FEB2024>(entity =>
        {
            entity.ToView("vw_GetCensusAllData_BKP_22FEB2024");
        });

        modelBuilder.Entity<vw_GetCensusAllData_BKP_28June2022>(entity =>
        {
            entity.ToView("vw_GetCensusAllData_BKP_28June2022");
        });

        modelBuilder.Entity<vw_GetCensusAllData_NEW>(entity =>
        {
            entity.ToView("vw_GetCensusAllData_NEW");
        });

        modelBuilder.Entity<vw_GetCensusAllData_TEST>(entity =>
        {
            entity.ToView("vw_GetCensusAllData_TEST");
        });

        modelBuilder.Entity<vw_GetCensusDataForLicensing>(entity =>
        {
            entity.ToView("vw_GetCensusDataForLicensing");
        });

        modelBuilder.Entity<vw_GetCensusQuacks>(entity =>
        {
            entity.ToView("vw_GetCensusQuacks");
        });

        modelBuilder.Entity<vw_GetCensusUpDateData>(entity =>
        {
            entity.ToView("vw_GetCensusUpDateData");
        });

        modelBuilder.Entity<vw_GetCensusUpDateData_BKP_14MAY2024>(entity =>
        {
            entity.ToView("vw_GetCensusUpDateData_BKP_14MAY2024");
        });

        modelBuilder.Entity<vw_GetCensus_HistoryAllData>(entity =>
        {
            entity.ToView("vw_GetCensus_HistoryAllData");
        });

        modelBuilder.Entity<vw_GetCensus_History_PHC_Data>(entity =>
        {
            entity.ToView("vw_GetCensus_History_PHC_Data");
        });

        modelBuilder.Entity<vw_GetCensus_PHC_Data>(entity =>
        {
            entity.ToView("vw_GetCensus_PHC_Data");
        });

        modelBuilder.Entity<vw_GetCensus_PHC_Data_Mobile>(entity =>
        {
            entity.ToView("vw_GetCensus_PHC_Data_Mobile");
        });

        modelBuilder.Entity<vw_GetCensus_PHC_Data_NEW>(entity =>
        {
            entity.ToView("vw_GetCensus_PHC_Data_NEW");
        });

        modelBuilder.Entity<vw_GetCensus_PHC_Data_Old>(entity =>
        {
            entity.ToView("vw_GetCensus_PHC_Data_Old");
        });

        modelBuilder.Entity<vw_GetCensus_PhoneCallAllData>(entity =>
        {
            entity.ToView("vw_GetCensus_PhoneCallAllData");
        });

        modelBuilder.Entity<vw_GetDataFromCensusForNewApp>(entity =>
        {
            entity.ToView("vw_GetDataFromCensusForNewApp");

            entity.Property(e => e.ID_PK).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<vw_GetExecutiveManagement_Regional>(entity =>
        {
            entity.ToView("vw_GetExecutiveManagement_Regional");
        });

        modelBuilder.Entity<vw_GetFinalIDWithMultipleRegNo>(entity =>
        {
            entity.ToView("vw_GetFinalIDWithMultipleRegNo");
        });

        modelBuilder.Entity<vw_GetHCEPaymentsVerifiedByFinance>(entity =>
        {
            entity.ToView("vw_GetHCEPaymentsVerifiedByFinance");
        });

        modelBuilder.Entity<vw_GetLatestPhoneCallStatus>(entity =>
        {
            entity.ToView("vw_GetLatestPhoneCallStatus");
        });

        modelBuilder.Entity<vw_GetLatestVisitStatus>(entity =>
        {
            entity.ToView("vw_GetLatestVisitStatus");
        });

        modelBuilder.Entity<vw_GetLegalConselWiseStats>(entity =>
        {
            entity.ToView("vw_GetLegalConselWiseStats");
        });

        modelBuilder.Entity<vw_GetMobileLatestHCEBasicInfo_Location>(entity =>
        {
            entity.ToView("vw_GetMobileLatestHCEBasicInfo_Location");
        });

        modelBuilder.Entity<vw_GetPHC_CensusCombineData>(entity =>
        {
            entity.ToView("vw_GetPHC_CensusCombineData");
        });

        modelBuilder.Entity<vw_GetPHC_CensusCombineData_25jan2018>(entity =>
        {
            entity.ToView("vw_GetPHC_CensusCombineData_25jan2018");
        });

        modelBuilder.Entity<vw_GetPatientComplaintForLAP>(entity =>
        {
            entity.ToView("vw_GetPatientComplaintForLAP");

            entity.Property(e => e.complaint_recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA>(entity =>
        {
            entity.ToView("vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA");
        });

        modelBuilder.Entity<vw_Legal_Complaint_List>(entity =>
        {
            entity.ToView("vw_Legal_Complaint_List");
        });

        modelBuilder.Entity<vw_LicensingFieldVisits>(entity =>
        {
            entity.ToView("vw_LicensingFieldVisits");
        });

        modelBuilder.Entity<vw_PhoneCall>(entity =>
        {
            entity.ToView("vw_PhoneCall");
        });

        modelBuilder.Entity<vw_Print_PaymentChallan>(entity =>
        {
            entity.ToView("vw_Print_PaymentChallan");
        });

        modelBuilder.Entity<vw_Print_PaymentChallan_Licensing>(entity =>
        {
            entity.ToView("vw_Print_PaymentChallan_Licensing");
        });

        modelBuilder.Entity<vw_Print_PaymentChallan_old>(entity =>
        {
            entity.ToView("vw_Print_PaymentChallan_old");
        });

        modelBuilder.Entity<vw_Search_Challan>(entity =>
        {
            entity.ToView("vw_Search_Challan");
        });

        modelBuilder.Entity<vw_TestMobileUser>(entity =>
        {
            entity.ToView("vw_TestMobileUser");
        });

        modelBuilder.Entity<vw_WeeklyHearingCount>(entity =>
        {
            entity.ToView("vw_WeeklyHearingCount");
        });

        modelBuilder.Entity<vw_WeeklyHearingScheduling>(entity =>
        {
            entity.ToView("vw_WeeklyHearingScheduling");

            entity.Property(e => e.recID).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<vw_complaints_basic_info>(entity =>
        {
            entity.ToView("vw_complaints_basic_info");
        });

        modelBuilder.Entity<vw_lics_data>(entity =>
        {
            entity.ToView("vw_lics_data");

            entity.Property(e => e.hcsp_recID).ValueGeneratedOnAdd();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
