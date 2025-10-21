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
public interface IQuackClusters_1KMService : IDisposable
{
 IEnumerable<QuackClusters_1KM> GetQuackClusters_1KMs();
IQueryable<QuackClusters_1KM> GetQuackClusters_1KMs(Expression<Func<QuackClusters_1KM, bool>> where);
QuackClusters_1KM GetQuackClusters_1KMById(int id);
void InsertQuackClusters_1KM(QuackClusters_1KM objQuackClusters_1KM);
void InsertBulkQuackClusters_1KM(IEnumerable<QuackClusters_1KM> objQuackClusters_1KM);
void UpdateQuackClusters_1KM(QuackClusters_1KM objQuackClusters_1KM);
void DeleteQuackClusters_1KM(QuackClusters_1KM objQuackClusters_1KM);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
