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
public interface IRL_Certificate_Update_4FEB2021Service : IDisposable
{
 IEnumerable<RL_Certificate_Update_4FEB2021> GetRL_Certificate_Update_4FEB2021s();
IQueryable<RL_Certificate_Update_4FEB2021> GetRL_Certificate_Update_4FEB2021s(Expression<Func<RL_Certificate_Update_4FEB2021, bool>> where);
RL_Certificate_Update_4FEB2021 GetRL_Certificate_Update_4FEB2021ById(int id);
void InsertRL_Certificate_Update_4FEB2021(RL_Certificate_Update_4FEB2021 objRL_Certificate_Update_4FEB2021);
void InsertBulkRL_Certificate_Update_4FEB2021(IEnumerable<RL_Certificate_Update_4FEB2021> objRL_Certificate_Update_4FEB2021);
void UpdateRL_Certificate_Update_4FEB2021(RL_Certificate_Update_4FEB2021 objRL_Certificate_Update_4FEB2021);
void DeleteRL_Certificate_Update_4FEB2021(RL_Certificate_Update_4FEB2021 objRL_Certificate_Update_4FEB2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
