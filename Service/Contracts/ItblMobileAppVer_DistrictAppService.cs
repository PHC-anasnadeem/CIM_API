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
public interface ItblMobileAppVer_DistrictAppService : IDisposable
{
 IEnumerable<tblMobileAppVer_DistrictApp> GettblMobileAppVer_DistrictApps();
IQueryable<tblMobileAppVer_DistrictApp> GettblMobileAppVer_DistrictApps(Expression<Func<tblMobileAppVer_DistrictApp, bool>> where);
tblMobileAppVer_DistrictApp GettblMobileAppVer_DistrictAppById(int id);
void InserttblMobileAppVer_DistrictApp(tblMobileAppVer_DistrictApp objtblMobileAppVer_DistrictApp);
void InsertBulktblMobileAppVer_DistrictApp(IEnumerable<tblMobileAppVer_DistrictApp> objtblMobileAppVer_DistrictApp);
void UpdatetblMobileAppVer_DistrictApp(tblMobileAppVer_DistrictApp objtblMobileAppVer_DistrictApp);
void DeletetblMobileAppVer_DistrictApp(tblMobileAppVer_DistrictApp objtblMobileAppVer_DistrictApp);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
