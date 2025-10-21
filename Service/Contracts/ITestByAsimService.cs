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
public interface ITestByAsimService : IDisposable
{
 IEnumerable<TestByAsim> GetTestByAsims();
IQueryable<TestByAsim> GetTestByAsims(Expression<Func<TestByAsim, bool>> where);
TestByAsim GetTestByAsimById(int id);
void InsertTestByAsim(TestByAsim objTestByAsim);
void InsertBulkTestByAsim(IEnumerable<TestByAsim> objTestByAsim);
void UpdateTestByAsim(TestByAsim objTestByAsim);
void DeleteTestByAsim(TestByAsim objTestByAsim);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
