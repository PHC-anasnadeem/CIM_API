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
public interface ItblCaseLitigation_BKP_02DEC2022Service : IDisposable
{
 IEnumerable<tblCaseLitigation_BKP_02DEC2022> GettblCaseLitigation_BKP_02DEC2022s();
IQueryable<tblCaseLitigation_BKP_02DEC2022> GettblCaseLitigation_BKP_02DEC2022s(Expression<Func<tblCaseLitigation_BKP_02DEC2022, bool>> where);
tblCaseLitigation_BKP_02DEC2022 GettblCaseLitigation_BKP_02DEC2022ById(int id);
void InserttblCaseLitigation_BKP_02DEC2022(tblCaseLitigation_BKP_02DEC2022 objtblCaseLitigation_BKP_02DEC2022);
void InsertBulktblCaseLitigation_BKP_02DEC2022(IEnumerable<tblCaseLitigation_BKP_02DEC2022> objtblCaseLitigation_BKP_02DEC2022);
void UpdatetblCaseLitigation_BKP_02DEC2022(tblCaseLitigation_BKP_02DEC2022 objtblCaseLitigation_BKP_02DEC2022);
void DeletetblCaseLitigation_BKP_02DEC2022(tblCaseLitigation_BKP_02DEC2022 objtblCaseLitigation_BKP_02DEC2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
