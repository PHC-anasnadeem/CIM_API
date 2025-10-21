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
public interface IPL_Cert_Update_5Jan2022Service : IDisposable
{
 IEnumerable<PL_Cert_Update_5Jan2022> GetPL_Cert_Update_5Jan2022s();
IQueryable<PL_Cert_Update_5Jan2022> GetPL_Cert_Update_5Jan2022s(Expression<Func<PL_Cert_Update_5Jan2022, bool>> where);
PL_Cert_Update_5Jan2022 GetPL_Cert_Update_5Jan2022ById(int id);
void InsertPL_Cert_Update_5Jan2022(PL_Cert_Update_5Jan2022 objPL_Cert_Update_5Jan2022);
void InsertBulkPL_Cert_Update_5Jan2022(IEnumerable<PL_Cert_Update_5Jan2022> objPL_Cert_Update_5Jan2022);
void UpdatePL_Cert_Update_5Jan2022(PL_Cert_Update_5Jan2022 objPL_Cert_Update_5Jan2022);
void DeletePL_Cert_Update_5Jan2022(PL_Cert_Update_5Jan2022 objPL_Cert_Update_5Jan2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
