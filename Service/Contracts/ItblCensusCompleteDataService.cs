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
public interface ItblCensusCompleteDataService : IDisposable
{
 IEnumerable<tblCensusCompleteData> GettblCensusCompleteDatas();
IQueryable<tblCensusCompleteData> GettblCensusCompleteDatas(Expression<Func<tblCensusCompleteData, bool>> where);
tblCensusCompleteData GettblCensusCompleteDataById(int id);
void InserttblCensusCompleteData(tblCensusCompleteData objtblCensusCompleteData);
void InsertBulktblCensusCompleteData(IEnumerable<tblCensusCompleteData> objtblCensusCompleteData);
void UpdatetblCensusCompleteData(tblCensusCompleteData objtblCensusCompleteData);
void DeletetblCensusCompleteData(tblCensusCompleteData objtblCensusCompleteData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
