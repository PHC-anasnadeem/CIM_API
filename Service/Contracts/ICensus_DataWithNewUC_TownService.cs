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
public interface ICensus_DataWithNewUC_TownService : IDisposable
{
 IEnumerable<Census_DataWithNewUC_Town> GetCensus_DataWithNewUC_Towns();
IQueryable<Census_DataWithNewUC_Town> GetCensus_DataWithNewUC_Towns(Expression<Func<Census_DataWithNewUC_Town, bool>> where);
Census_DataWithNewUC_Town GetCensus_DataWithNewUC_TownById(int id);
void InsertCensus_DataWithNewUC_Town(Census_DataWithNewUC_Town objCensus_DataWithNewUC_Town);
void InsertBulkCensus_DataWithNewUC_Town(IEnumerable<Census_DataWithNewUC_Town> objCensus_DataWithNewUC_Town);
void UpdateCensus_DataWithNewUC_Town(Census_DataWithNewUC_Town objCensus_DataWithNewUC_Town);
void DeleteCensus_DataWithNewUC_Town(Census_DataWithNewUC_Town objCensus_DataWithNewUC_Town);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
