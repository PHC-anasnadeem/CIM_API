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
public interface IPL_Cert_Update_7thJan2022_B5Service : IDisposable
{
 IEnumerable<PL_Cert_Update_7thJan2022_B5> GetPL_Cert_Update_7thJan2022_B5s();
IQueryable<PL_Cert_Update_7thJan2022_B5> GetPL_Cert_Update_7thJan2022_B5s(Expression<Func<PL_Cert_Update_7thJan2022_B5, bool>> where);
PL_Cert_Update_7thJan2022_B5 GetPL_Cert_Update_7thJan2022_B5ById(int id);
void InsertPL_Cert_Update_7thJan2022_B5(PL_Cert_Update_7thJan2022_B5 objPL_Cert_Update_7thJan2022_B5);
void InsertBulkPL_Cert_Update_7thJan2022_B5(IEnumerable<PL_Cert_Update_7thJan2022_B5> objPL_Cert_Update_7thJan2022_B5);
void UpdatePL_Cert_Update_7thJan2022_B5(PL_Cert_Update_7thJan2022_B5 objPL_Cert_Update_7thJan2022_B5);
void DeletePL_Cert_Update_7thJan2022_B5(PL_Cert_Update_7thJan2022_B5 objPL_Cert_Update_7thJan2022_B5);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
