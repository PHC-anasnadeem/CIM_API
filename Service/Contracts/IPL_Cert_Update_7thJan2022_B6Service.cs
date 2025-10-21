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
public interface IPL_Cert_Update_7thJan2022_B6Service : IDisposable
{
 IEnumerable<PL_Cert_Update_7thJan2022_B6> GetPL_Cert_Update_7thJan2022_B6s();
IQueryable<PL_Cert_Update_7thJan2022_B6> GetPL_Cert_Update_7thJan2022_B6s(Expression<Func<PL_Cert_Update_7thJan2022_B6, bool>> where);
PL_Cert_Update_7thJan2022_B6 GetPL_Cert_Update_7thJan2022_B6ById(int id);
void InsertPL_Cert_Update_7thJan2022_B6(PL_Cert_Update_7thJan2022_B6 objPL_Cert_Update_7thJan2022_B6);
void InsertBulkPL_Cert_Update_7thJan2022_B6(IEnumerable<PL_Cert_Update_7thJan2022_B6> objPL_Cert_Update_7thJan2022_B6);
void UpdatePL_Cert_Update_7thJan2022_B6(PL_Cert_Update_7thJan2022_B6 objPL_Cert_Update_7thJan2022_B6);
void DeletePL_Cert_Update_7thJan2022_B6(PL_Cert_Update_7thJan2022_B6 objPL_Cert_Update_7thJan2022_B6);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
