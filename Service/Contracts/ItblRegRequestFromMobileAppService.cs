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
public interface ItblRegRequestFromMobileAppService : IDisposable
{
 IEnumerable<tblRegRequestFromMobileApp> GettblRegRequestFromMobileApps();
IQueryable<tblRegRequestFromMobileApp> GettblRegRequestFromMobileApps(Expression<Func<tblRegRequestFromMobileApp, bool>> where);
tblRegRequestFromMobileApp GettblRegRequestFromMobileAppById(int id);
void InserttblRegRequestFromMobileApp(tblRegRequestFromMobileApp objtblRegRequestFromMobileApp);
void InsertBulktblRegRequestFromMobileApp(IEnumerable<tblRegRequestFromMobileApp> objtblRegRequestFromMobileApp);
void UpdatetblRegRequestFromMobileApp(tblRegRequestFromMobileApp objtblRegRequestFromMobileApp);
void DeletetblRegRequestFromMobileApp(tblRegRequestFromMobileApp objtblRegRequestFromMobileApp);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
