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
public interface IUnRegPointToPointDistanceMatrixAllService : IDisposable
{
 IEnumerable<UnRegPointToPointDistanceMatrixAll> GetUnRegPointToPointDistanceMatrixAlls();
IQueryable<UnRegPointToPointDistanceMatrixAll> GetUnRegPointToPointDistanceMatrixAlls(Expression<Func<UnRegPointToPointDistanceMatrixAll, bool>> where);
UnRegPointToPointDistanceMatrixAll GetUnRegPointToPointDistanceMatrixAllById(int id);
void InsertUnRegPointToPointDistanceMatrixAll(UnRegPointToPointDistanceMatrixAll objUnRegPointToPointDistanceMatrixAll);
void InsertBulkUnRegPointToPointDistanceMatrixAll(IEnumerable<UnRegPointToPointDistanceMatrixAll> objUnRegPointToPointDistanceMatrixAll);
void UpdateUnRegPointToPointDistanceMatrixAll(UnRegPointToPointDistanceMatrixAll objUnRegPointToPointDistanceMatrixAll);
void DeleteUnRegPointToPointDistanceMatrixAll(UnRegPointToPointDistanceMatrixAll objUnRegPointToPointDistanceMatrixAll);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
