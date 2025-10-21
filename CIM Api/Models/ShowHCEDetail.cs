namespace CIM_Api.Models
{
    public class ShowHCEDetail
    {
        public string HCEName { get; set; }
        public string HCEAddress { get; set; }
        public string District { get; set; }
        public string SectorType { get; set; }
        public string OrgType { get; set; }
        public string HCSPType { get; set; }
        public string HCSPName { get; set; }
        public string HCSPSO { get; set; }
        public string HCSPCNIC { get; set; }
        public string HCSPContactNo { get; set; }
        public string RegNum { get; set; }
        public string RegStatus { get; set; }
        public string CouncilName { get; set; }
        public string CouncilNum { get; set; }
        public string CouncilStatus { get; set; }
        public string RemarksByPHCSurveyor { get; set; }
        public string CategoryFromLookup { get; set; }
        public string SubCategoryFromLookup { get; set; }
        public string LastVisitedBy { get; set; }
        public string RecordLockedForUpdate { get; set; }
        public string CategoryDesc { get; set; }
        public string SubCategoryDesc { get; set; }
        public string TypeDesc { get; set; }
        public string LastVisitedStatus { get; set; }
        public string ActionTakenFromLookup { get; set; }
        public string ActionDesc { get; set; }
        public double? lat { get; set; }
        public double? lng { get; set; }
        public string RegType { get; set; }
        public double? total_beds { get; set; }
        public string QuackCategory { get; set; }
        public string QuackCategoryOther { get; set; }
        public string UserName { get; set; }
        public string CorrectLoc { get; set; }
        public string CurrentLoc { get; set; }
        public string DistanceDiff { get; set; }
        public DateTime? LastVisitedDate { get; set; }
        public string MarkSurvCount { get; set; }
    }
}
