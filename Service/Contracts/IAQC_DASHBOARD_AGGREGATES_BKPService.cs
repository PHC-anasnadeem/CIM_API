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
public interface IAQC_DASHBOARD_AGGREGATES_BKPService : IDisposable
{
 IEnumerable<AQC_DASHBOARD_AGGREGATES_BKP> GetAQC_DASHBOARD_AGGREGATES_BKPs();
IQueryable<AQC_DASHBOARD_AGGREGATES_BKP> GetAQC_DASHBOARD_AGGREGATES_BKPs(Expression<Func<AQC_DASHBOARD_AGGREGATES_BKP, bool>> where);
AQC_DASHBOARD_AGGREGATES_BKP GetAQC_DASHBOARD_AGGREGATES_BKPById(int id);
void InsertAQC_DASHBOARD_AGGREGATES_BKP(AQC_DASHBOARD_AGGREGATES_BKP objAQC_DASHBOARD_AGGREGATES_BKP);
void InsertBulkAQC_DASHBOARD_AGGREGATES_BKP(IEnumerable<AQC_DASHBOARD_AGGREGATES_BKP> objAQC_DASHBOARD_AGGREGATES_BKP);
void UpdateAQC_DASHBOARD_AGGREGATES_BKP(AQC_DASHBOARD_AGGREGATES_BKP objAQC_DASHBOARD_AGGREGATES_BKP);
void DeleteAQC_DASHBOARD_AGGREGATES_BKP(AQC_DASHBOARD_AGGREGATES_BKP objAQC_DASHBOARD_AGGREGATES_BKP);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
