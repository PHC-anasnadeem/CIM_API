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
public interface ItblCensusCompleteData_duplicate_IDService : IDisposable
{
 IEnumerable<tblCensusCompleteData_duplicate_ID> GettblCensusCompleteData_duplicate_IDs();
IQueryable<tblCensusCompleteData_duplicate_ID> GettblCensusCompleteData_duplicate_IDs(Expression<Func<tblCensusCompleteData_duplicate_ID, bool>> where);
tblCensusCompleteData_duplicate_ID GettblCensusCompleteData_duplicate_IDById(int id);
void InserttblCensusCompleteData_duplicate_ID(tblCensusCompleteData_duplicate_ID objtblCensusCompleteData_duplicate_ID);
void InsertBulktblCensusCompleteData_duplicate_ID(IEnumerable<tblCensusCompleteData_duplicate_ID> objtblCensusCompleteData_duplicate_ID);
void UpdatetblCensusCompleteData_duplicate_ID(tblCensusCompleteData_duplicate_ID objtblCensusCompleteData_duplicate_ID);
void DeletetblCensusCompleteData_duplicate_ID(tblCensusCompleteData_duplicate_ID objtblCensusCompleteData_duplicate_ID);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
