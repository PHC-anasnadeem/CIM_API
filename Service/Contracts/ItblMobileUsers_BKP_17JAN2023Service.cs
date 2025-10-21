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
public interface ItblMobileUsers_BKP_17JAN2023Service : IDisposable
{
 IEnumerable<tblMobileUsers_BKP_17JAN2023> GettblMobileUsers_BKP_17JAN2023s();
IQueryable<tblMobileUsers_BKP_17JAN2023> GettblMobileUsers_BKP_17JAN2023s(Expression<Func<tblMobileUsers_BKP_17JAN2023, bool>> where);
tblMobileUsers_BKP_17JAN2023 GettblMobileUsers_BKP_17JAN2023ById(int id);
void InserttblMobileUsers_BKP_17JAN2023(tblMobileUsers_BKP_17JAN2023 objtblMobileUsers_BKP_17JAN2023);
void InsertBulktblMobileUsers_BKP_17JAN2023(IEnumerable<tblMobileUsers_BKP_17JAN2023> objtblMobileUsers_BKP_17JAN2023);
void UpdatetblMobileUsers_BKP_17JAN2023(tblMobileUsers_BKP_17JAN2023 objtblMobileUsers_BKP_17JAN2023);
void DeletetblMobileUsers_BKP_17JAN2023(tblMobileUsers_BKP_17JAN2023 objtblMobileUsers_BKP_17JAN2023);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
