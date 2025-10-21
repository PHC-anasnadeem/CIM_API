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
public interface ItblCensusCompleteData_HistoryService : IDisposable
{
 IEnumerable<tblCensusCompleteData_History> GettblCensusCompleteData_Historys();
IQueryable<tblCensusCompleteData_History> GettblCensusCompleteData_Historys(Expression<Func<tblCensusCompleteData_History, bool>> where);
tblCensusCompleteData_History GettblCensusCompleteData_HistoryById(int id);
void InserttblCensusCompleteData_History(tblCensusCompleteData_History objtblCensusCompleteData_History);
void InsertBulktblCensusCompleteData_History(IEnumerable<tblCensusCompleteData_History> objtblCensusCompleteData_History);
void UpdatetblCensusCompleteData_History(tblCensusCompleteData_History objtblCensusCompleteData_History);
void DeletetblCensusCompleteData_History(tblCensusCompleteData_History objtblCensusCompleteData_History);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
