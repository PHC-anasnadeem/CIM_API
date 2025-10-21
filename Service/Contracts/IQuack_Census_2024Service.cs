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
public interface IQuack_Census_2024Service : IDisposable
{
 IEnumerable<Quack_Census_2024> GetQuack_Census_2024s();
IQueryable<Quack_Census_2024> GetQuack_Census_2024s(Expression<Func<Quack_Census_2024, bool>> where);
Quack_Census_2024 GetQuack_Census_2024ById(int id);
void InsertQuack_Census_2024(Quack_Census_2024 objQuack_Census_2024);
void InsertBulkQuack_Census_2024(IEnumerable<Quack_Census_2024> objQuack_Census_2024);
void UpdateQuack_Census_2024(Quack_Census_2024 objQuack_Census_2024);
void DeleteQuack_Census_2024(Quack_Census_2024 objQuack_Census_2024);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
