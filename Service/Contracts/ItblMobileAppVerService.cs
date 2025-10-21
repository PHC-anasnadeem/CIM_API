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
public interface ItblMobileAppVerService : IDisposable
{
 IEnumerable<tblMobileAppVer> GettblMobileAppVers();
IQueryable<tblMobileAppVer> GettblMobileAppVers(Expression<Func<tblMobileAppVer, bool>> where);
tblMobileAppVer GettblMobileAppVerById(int id);
void InserttblMobileAppVer(tblMobileAppVer objtblMobileAppVer);
void InsertBulktblMobileAppVer(IEnumerable<tblMobileAppVer> objtblMobileAppVer);
void UpdatetblMobileAppVer(tblMobileAppVer objtblMobileAppVer);
void DeletetblMobileAppVer(tblMobileAppVer objtblMobileAppVer);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
