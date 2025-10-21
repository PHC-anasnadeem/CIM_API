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
public interface IRL_Certificate_Update_4FEB2021_Service : IDisposable
{
 IEnumerable<RL_Certificate_Update_4FEB2021_> GetRL_Certificate_Update_4FEB2021_s();
IQueryable<RL_Certificate_Update_4FEB2021_> GetRL_Certificate_Update_4FEB2021_s(Expression<Func<RL_Certificate_Update_4FEB2021_, bool>> where);
RL_Certificate_Update_4FEB2021_ GetRL_Certificate_Update_4FEB2021_ById(int id);
void InsertRL_Certificate_Update_4FEB2021_(RL_Certificate_Update_4FEB2021_ objRL_Certificate_Update_4FEB2021_);
void InsertBulkRL_Certificate_Update_4FEB2021_(IEnumerable<RL_Certificate_Update_4FEB2021_> objRL_Certificate_Update_4FEB2021_);
void UpdateRL_Certificate_Update_4FEB2021_(RL_Certificate_Update_4FEB2021_ objRL_Certificate_Update_4FEB2021_);
void DeleteRL_Certificate_Update_4FEB2021_(RL_Certificate_Update_4FEB2021_ objRL_Certificate_Update_4FEB2021_);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
