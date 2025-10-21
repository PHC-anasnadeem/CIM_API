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
public interface IExecutiveManagementService : IDisposable
{
 IEnumerable<ExecutiveManagement> GetExecutiveManagements();
IQueryable<ExecutiveManagement> GetExecutiveManagements(Expression<Func<ExecutiveManagement, bool>> where);
ExecutiveManagement GetExecutiveManagementById(int id);
void InsertExecutiveManagement(ExecutiveManagement objExecutiveManagement);
void InsertBulkExecutiveManagement(IEnumerable<ExecutiveManagement> objExecutiveManagement);
void UpdateExecutiveManagement(ExecutiveManagement objExecutiveManagement);
void DeleteExecutiveManagement(ExecutiveManagement objExecutiveManagement);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
