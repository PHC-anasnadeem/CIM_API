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
public interface IRG_Cert_Update_5Jan2022Service : IDisposable
{
 IEnumerable<RG_Cert_Update_5Jan2022> GetRG_Cert_Update_5Jan2022s();
IQueryable<RG_Cert_Update_5Jan2022> GetRG_Cert_Update_5Jan2022s(Expression<Func<RG_Cert_Update_5Jan2022, bool>> where);
RG_Cert_Update_5Jan2022 GetRG_Cert_Update_5Jan2022ById(int id);
void InsertRG_Cert_Update_5Jan2022(RG_Cert_Update_5Jan2022 objRG_Cert_Update_5Jan2022);
void InsertBulkRG_Cert_Update_5Jan2022(IEnumerable<RG_Cert_Update_5Jan2022> objRG_Cert_Update_5Jan2022);
void UpdateRG_Cert_Update_5Jan2022(RG_Cert_Update_5Jan2022 objRG_Cert_Update_5Jan2022);
void DeleteRG_Cert_Update_5Jan2022(RG_Cert_Update_5Jan2022 objRG_Cert_Update_5Jan2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
