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
public interface IErrorService : IDisposable
{
 IEnumerable<Error> GetErrors();
IQueryable<Error> GetErrors(Expression<Func<Error, bool>> where);
Error GetErrorById(int id);
void InsertError(Error objError);
void InsertBulkError(IEnumerable<Error> objError);
void UpdateError(Error objError);
void DeleteError(Error objError);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
