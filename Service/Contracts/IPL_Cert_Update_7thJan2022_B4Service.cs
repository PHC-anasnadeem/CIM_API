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
public interface IPL_Cert_Update_7thJan2022_B4Service : IDisposable
{
 IEnumerable<PL_Cert_Update_7thJan2022_B4> GetPL_Cert_Update_7thJan2022_B4s();
IQueryable<PL_Cert_Update_7thJan2022_B4> GetPL_Cert_Update_7thJan2022_B4s(Expression<Func<PL_Cert_Update_7thJan2022_B4, bool>> where);
PL_Cert_Update_7thJan2022_B4 GetPL_Cert_Update_7thJan2022_B4ById(int id);
void InsertPL_Cert_Update_7thJan2022_B4(PL_Cert_Update_7thJan2022_B4 objPL_Cert_Update_7thJan2022_B4);
void InsertBulkPL_Cert_Update_7thJan2022_B4(IEnumerable<PL_Cert_Update_7thJan2022_B4> objPL_Cert_Update_7thJan2022_B4);
void UpdatePL_Cert_Update_7thJan2022_B4(PL_Cert_Update_7thJan2022_B4 objPL_Cert_Update_7thJan2022_B4);
void DeletePL_Cert_Update_7thJan2022_B4(PL_Cert_Update_7thJan2022_B4 objPL_Cert_Update_7thJan2022_B4);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
