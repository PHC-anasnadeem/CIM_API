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
public interface ItblCensusCompleteData_BKP_27JAN2025Service : IDisposable
{
 IEnumerable<tblCensusCompleteData_BKP_27JAN2025> GettblCensusCompleteData_BKP_27JAN2025s();
IQueryable<tblCensusCompleteData_BKP_27JAN2025> GettblCensusCompleteData_BKP_27JAN2025s(Expression<Func<tblCensusCompleteData_BKP_27JAN2025, bool>> where);
tblCensusCompleteData_BKP_27JAN2025 GettblCensusCompleteData_BKP_27JAN2025ById(int id);
void InserttblCensusCompleteData_BKP_27JAN2025(tblCensusCompleteData_BKP_27JAN2025 objtblCensusCompleteData_BKP_27JAN2025);
void InsertBulktblCensusCompleteData_BKP_27JAN2025(IEnumerable<tblCensusCompleteData_BKP_27JAN2025> objtblCensusCompleteData_BKP_27JAN2025);
void UpdatetblCensusCompleteData_BKP_27JAN2025(tblCensusCompleteData_BKP_27JAN2025 objtblCensusCompleteData_BKP_27JAN2025);
void DeletetblCensusCompleteData_BKP_27JAN2025(tblCensusCompleteData_BKP_27JAN2025 objtblCensusCompleteData_BKP_27JAN2025);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
