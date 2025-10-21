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
public interface IAQC_DASHBOARD_AGGREGATESService : IDisposable
{
 IEnumerable<AQC_DASHBOARD_AGGREGATES> GetAQC_DASHBOARD_AGGREGATESs();
IQueryable<AQC_DASHBOARD_AGGREGATES> GetAQC_DASHBOARD_AGGREGATESs(Expression<Func<AQC_DASHBOARD_AGGREGATES, bool>> where);
AQC_DASHBOARD_AGGREGATES GetAQC_DASHBOARD_AGGREGATESById(int id);
void InsertAQC_DASHBOARD_AGGREGATES(AQC_DASHBOARD_AGGREGATES objAQC_DASHBOARD_AGGREGATES);
void InsertBulkAQC_DASHBOARD_AGGREGATES(IEnumerable<AQC_DASHBOARD_AGGREGATES> objAQC_DASHBOARD_AGGREGATES);
void UpdateAQC_DASHBOARD_AGGREGATES(AQC_DASHBOARD_AGGREGATES objAQC_DASHBOARD_AGGREGATES);
void DeleteAQC_DASHBOARD_AGGREGATES(AQC_DASHBOARD_AGGREGATES objAQC_DASHBOARD_AGGREGATES);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
