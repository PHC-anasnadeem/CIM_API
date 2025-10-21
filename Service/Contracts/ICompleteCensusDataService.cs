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
public interface ICompleteCensusDataService : IDisposable
{
 IEnumerable<CompleteCensusData> GetCompleteCensusDatas();
IQueryable<CompleteCensusData> GetCompleteCensusDatas(Expression<Func<CompleteCensusData, bool>> where);
CompleteCensusData GetCompleteCensusDataById(int id);
void InsertCompleteCensusData(CompleteCensusData objCompleteCensusData);
void InsertBulkCompleteCensusData(IEnumerable<CompleteCensusData> objCompleteCensusData);
void UpdateCompleteCensusData(CompleteCensusData objCompleteCensusData);
void DeleteCompleteCensusData(CompleteCensusData objCompleteCensusData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
