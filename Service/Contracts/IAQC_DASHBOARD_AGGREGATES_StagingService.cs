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
public interface IAQC_DASHBOARD_AGGREGATES_StagingService : IDisposable
{
 IEnumerable<AQC_DASHBOARD_AGGREGATES_Staging> GetAQC_DASHBOARD_AGGREGATES_Stagings();
IQueryable<AQC_DASHBOARD_AGGREGATES_Staging> GetAQC_DASHBOARD_AGGREGATES_Stagings(Expression<Func<AQC_DASHBOARD_AGGREGATES_Staging, bool>> where);
AQC_DASHBOARD_AGGREGATES_Staging GetAQC_DASHBOARD_AGGREGATES_StagingById(int id);
void InsertAQC_DASHBOARD_AGGREGATES_Staging(AQC_DASHBOARD_AGGREGATES_Staging objAQC_DASHBOARD_AGGREGATES_Staging);
void InsertBulkAQC_DASHBOARD_AGGREGATES_Staging(IEnumerable<AQC_DASHBOARD_AGGREGATES_Staging> objAQC_DASHBOARD_AGGREGATES_Staging);
void UpdateAQC_DASHBOARD_AGGREGATES_Staging(AQC_DASHBOARD_AGGREGATES_Staging objAQC_DASHBOARD_AGGREGATES_Staging);
void DeleteAQC_DASHBOARD_AGGREGATES_Staging(AQC_DASHBOARD_AGGREGATES_Staging objAQC_DASHBOARD_AGGREGATES_Staging);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
