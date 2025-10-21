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
public interface ItblMobileUsers_BKP_10FEB2022Service : IDisposable
{
 IEnumerable<tblMobileUsers_BKP_10FEB2022> GettblMobileUsers_BKP_10FEB2022s();
IQueryable<tblMobileUsers_BKP_10FEB2022> GettblMobileUsers_BKP_10FEB2022s(Expression<Func<tblMobileUsers_BKP_10FEB2022, bool>> where);
tblMobileUsers_BKP_10FEB2022 GettblMobileUsers_BKP_10FEB2022ById(int id);
void InserttblMobileUsers_BKP_10FEB2022(tblMobileUsers_BKP_10FEB2022 objtblMobileUsers_BKP_10FEB2022);
void InsertBulktblMobileUsers_BKP_10FEB2022(IEnumerable<tblMobileUsers_BKP_10FEB2022> objtblMobileUsers_BKP_10FEB2022);
void UpdatetblMobileUsers_BKP_10FEB2022(tblMobileUsers_BKP_10FEB2022 objtblMobileUsers_BKP_10FEB2022);
void DeletetblMobileUsers_BKP_10FEB2022(tblMobileUsers_BKP_10FEB2022 objtblMobileUsers_BKP_10FEB2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
