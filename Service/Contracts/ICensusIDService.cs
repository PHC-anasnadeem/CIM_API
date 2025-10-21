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
public interface ICensusIDService : IDisposable
{
 IEnumerable<CensusID> GetCensusIDs();
IQueryable<CensusID> GetCensusIDs(Expression<Func<CensusID, bool>> where);
CensusID GetCensusIDById(int id);
void InsertCensusID(CensusID objCensusID);
void InsertBulkCensusID(IEnumerable<CensusID> objCensusID);
void UpdateCensusID(CensusID objCensusID);
void DeleteCensusID(CensusID objCensusID);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
