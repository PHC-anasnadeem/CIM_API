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
public interface IUnregisterClusters_250MService : IDisposable
{
 IEnumerable<UnregisterClusters_250M> GetUnregisterClusters_250Ms();
IQueryable<UnregisterClusters_250M> GetUnregisterClusters_250Ms(Expression<Func<UnregisterClusters_250M, bool>> where);
UnregisterClusters_250M GetUnregisterClusters_250MById(int id);
void InsertUnregisterClusters_250M(UnregisterClusters_250M objUnregisterClusters_250M);
void InsertBulkUnregisterClusters_250M(IEnumerable<UnregisterClusters_250M> objUnregisterClusters_250M);
void UpdateUnregisterClusters_250M(UnregisterClusters_250M objUnregisterClusters_250M);
void DeleteUnregisterClusters_250M(UnregisterClusters_250M objUnregisterClusters_250M);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
