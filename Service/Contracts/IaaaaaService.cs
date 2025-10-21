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
public interface IaaaaaService : IDisposable
{
 IEnumerable<aaaaa> Getaaaaas();
IQueryable<aaaaa> Getaaaaas(Expression<Func<aaaaa, bool>> where);
aaaaa GetaaaaaById(int id);
void Insertaaaaa(aaaaa objaaaaa);
void InsertBulkaaaaa(IEnumerable<aaaaa> objaaaaa);
void Updateaaaaa(aaaaa objaaaaa);
void Deleteaaaaa(aaaaa objaaaaa);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
