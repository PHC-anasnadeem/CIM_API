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
public interface IRL_Cert_Update_31thDec2021Service : IDisposable
{
 IEnumerable<RL_Cert_Update_31thDec2021> GetRL_Cert_Update_31thDec2021s();
IQueryable<RL_Cert_Update_31thDec2021> GetRL_Cert_Update_31thDec2021s(Expression<Func<RL_Cert_Update_31thDec2021, bool>> where);
RL_Cert_Update_31thDec2021 GetRL_Cert_Update_31thDec2021ById(int id);
void InsertRL_Cert_Update_31thDec2021(RL_Cert_Update_31thDec2021 objRL_Cert_Update_31thDec2021);
void InsertBulkRL_Cert_Update_31thDec2021(IEnumerable<RL_Cert_Update_31thDec2021> objRL_Cert_Update_31thDec2021);
void UpdateRL_Cert_Update_31thDec2021(RL_Cert_Update_31thDec2021 objRL_Cert_Update_31thDec2021);
void DeleteRL_Cert_Update_31thDec2021(RL_Cert_Update_31thDec2021 objRL_Cert_Update_31thDec2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
