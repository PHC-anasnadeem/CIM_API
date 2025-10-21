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
public interface ICensusUnRegDataService : IDisposable
{
 IEnumerable<CensusUnRegData> GetCensusUnRegDatas();
IQueryable<CensusUnRegData> GetCensusUnRegDatas(Expression<Func<CensusUnRegData, bool>> where);
CensusUnRegData GetCensusUnRegDataById(int id);
void InsertCensusUnRegData(CensusUnRegData objCensusUnRegData);
void InsertBulkCensusUnRegData(IEnumerable<CensusUnRegData> objCensusUnRegData);
void UpdateCensusUnRegData(CensusUnRegData objCensusUnRegData);
void DeleteCensusUnRegData(CensusUnRegData objCensusUnRegData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
