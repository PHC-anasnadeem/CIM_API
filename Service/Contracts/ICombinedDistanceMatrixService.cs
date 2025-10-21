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
public interface ICombinedDistanceMatrixService : IDisposable
{
 IEnumerable<CombinedDistanceMatrix> GetCombinedDistanceMatrixs();
IQueryable<CombinedDistanceMatrix> GetCombinedDistanceMatrixs(Expression<Func<CombinedDistanceMatrix, bool>> where);
CombinedDistanceMatrix GetCombinedDistanceMatrixById(int id);
void InsertCombinedDistanceMatrix(CombinedDistanceMatrix objCombinedDistanceMatrix);
void InsertBulkCombinedDistanceMatrix(IEnumerable<CombinedDistanceMatrix> objCombinedDistanceMatrix);
void UpdateCombinedDistanceMatrix(CombinedDistanceMatrix objCombinedDistanceMatrix);
void DeleteCombinedDistanceMatrix(CombinedDistanceMatrix objCombinedDistanceMatrix);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
