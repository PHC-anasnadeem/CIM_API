namespace CIM_Api.Models
{
    public class ExtremeSearchModel
    {
        public List<ExtremeFilter> filters;
        public List<ExtremeParam> defaultParam;
        public string orderBy;
        public string orderDirection;
        public string isExport;
        public string groupBy;
        public long? skip;
        public long? take;
        public int ModuleID;
        public int RoleID;
        public int? UserID;
        public string CPSA_Status;
        public string Workflow_Status;
    }

    public class ExtremeFilter
    {
        public string columnName;
        public string OperatorName;
        public string filterValue;
    }
    public class ExtremeParam
    {
        public string paramName;
        public string paramValue;
    }
}
