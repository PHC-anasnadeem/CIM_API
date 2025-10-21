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
public interface ItblCaseLitigation_02Nov2021Service : IDisposable
{
 IEnumerable<tblCaseLitigation_02Nov2021> GettblCaseLitigation_02Nov2021s();
IQueryable<tblCaseLitigation_02Nov2021> GettblCaseLitigation_02Nov2021s(Expression<Func<tblCaseLitigation_02Nov2021, bool>> where);
tblCaseLitigation_02Nov2021 GettblCaseLitigation_02Nov2021ById(int id);
void InserttblCaseLitigation_02Nov2021(tblCaseLitigation_02Nov2021 objtblCaseLitigation_02Nov2021);
void InsertBulktblCaseLitigation_02Nov2021(IEnumerable<tblCaseLitigation_02Nov2021> objtblCaseLitigation_02Nov2021);
void UpdatetblCaseLitigation_02Nov2021(tblCaseLitigation_02Nov2021 objtblCaseLitigation_02Nov2021);
void DeletetblCaseLitigation_02Nov2021(tblCaseLitigation_02Nov2021 objtblCaseLitigation_02Nov2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
