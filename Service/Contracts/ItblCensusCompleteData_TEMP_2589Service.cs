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
public interface ItblCensusCompleteData_TEMP_2589Service : IDisposable
{
 IEnumerable<tblCensusCompleteData_TEMP_2589> GettblCensusCompleteData_TEMP_2589s();
IQueryable<tblCensusCompleteData_TEMP_2589> GettblCensusCompleteData_TEMP_2589s(Expression<Func<tblCensusCompleteData_TEMP_2589, bool>> where);
tblCensusCompleteData_TEMP_2589 GettblCensusCompleteData_TEMP_2589ById(int id);
void InserttblCensusCompleteData_TEMP_2589(tblCensusCompleteData_TEMP_2589 objtblCensusCompleteData_TEMP_2589);
void InsertBulktblCensusCompleteData_TEMP_2589(IEnumerable<tblCensusCompleteData_TEMP_2589> objtblCensusCompleteData_TEMP_2589);
void UpdatetblCensusCompleteData_TEMP_2589(tblCensusCompleteData_TEMP_2589 objtblCensusCompleteData_TEMP_2589);
void DeletetblCensusCompleteData_TEMP_2589(tblCensusCompleteData_TEMP_2589 objtblCensusCompleteData_TEMP_2589);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
