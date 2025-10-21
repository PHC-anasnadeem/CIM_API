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
public interface ICombinedDistanceMatrix1KMService : IDisposable
{
 IEnumerable<CombinedDistanceMatrix1KM> GetCombinedDistanceMatrix1KMs();
IQueryable<CombinedDistanceMatrix1KM> GetCombinedDistanceMatrix1KMs(Expression<Func<CombinedDistanceMatrix1KM, bool>> where);
CombinedDistanceMatrix1KM GetCombinedDistanceMatrix1KMById(int id);
void InsertCombinedDistanceMatrix1KM(CombinedDistanceMatrix1KM objCombinedDistanceMatrix1KM);
void InsertBulkCombinedDistanceMatrix1KM(IEnumerable<CombinedDistanceMatrix1KM> objCombinedDistanceMatrix1KM);
void UpdateCombinedDistanceMatrix1KM(CombinedDistanceMatrix1KM objCombinedDistanceMatrix1KM);
void DeleteCombinedDistanceMatrix1KM(CombinedDistanceMatrix1KM objCombinedDistanceMatrix1KM);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
