using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface IAQC_DASHBOARD_AGGREGATES_TempService : IDisposable
{
 IEnumerable<AQC_DASHBOARD_AGGREGATES_Temp> GetAQC_DASHBOARD_AGGREGATES_Temps();
IQueryable<AQC_DASHBOARD_AGGREGATES_Temp> GetAQC_DASHBOARD_AGGREGATES_Temps(Expression<Func<AQC_DASHBOARD_AGGREGATES_Temp, bool>> where);
AQC_DASHBOARD_AGGREGATES_Temp GetAQC_DASHBOARD_AGGREGATES_TempById(int id);
void InsertAQC_DASHBOARD_AGGREGATES_Temp(AQC_DASHBOARD_AGGREGATES_Temp objAQC_DASHBOARD_AGGREGATES_Temp);
void InsertBulkAQC_DASHBOARD_AGGREGATES_Temp(IEnumerable<AQC_DASHBOARD_AGGREGATES_Temp> objAQC_DASHBOARD_AGGREGATES_Temp);
void UpdateAQC_DASHBOARD_AGGREGATES_Temp(AQC_DASHBOARD_AGGREGATES_Temp objAQC_DASHBOARD_AGGREGATES_Temp);
void DeleteAQC_DASHBOARD_AGGREGATES_Temp(AQC_DASHBOARD_AGGREGATES_Temp objAQC_DASHBOARD_AGGREGATES_Temp);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
