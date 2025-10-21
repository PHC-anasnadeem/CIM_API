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
public interface IPL_Cert_Update_7thJan2022_B9Service : IDisposable
{
 IEnumerable<PL_Cert_Update_7thJan2022_B9> GetPL_Cert_Update_7thJan2022_B9s();
IQueryable<PL_Cert_Update_7thJan2022_B9> GetPL_Cert_Update_7thJan2022_B9s(Expression<Func<PL_Cert_Update_7thJan2022_B9, bool>> where);
PL_Cert_Update_7thJan2022_B9 GetPL_Cert_Update_7thJan2022_B9ById(int id);
void InsertPL_Cert_Update_7thJan2022_B9(PL_Cert_Update_7thJan2022_B9 objPL_Cert_Update_7thJan2022_B9);
void InsertBulkPL_Cert_Update_7thJan2022_B9(IEnumerable<PL_Cert_Update_7thJan2022_B9> objPL_Cert_Update_7thJan2022_B9);
void UpdatePL_Cert_Update_7thJan2022_B9(PL_Cert_Update_7thJan2022_B9 objPL_Cert_Update_7thJan2022_B9);
void DeletePL_Cert_Update_7thJan2022_B9(PL_Cert_Update_7thJan2022_B9 objPL_Cert_Update_7thJan2022_B9);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
