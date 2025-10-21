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
public interface ItblCensusCompleteData_BKP_21Mar2022Service : IDisposable
{
 IEnumerable<tblCensusCompleteData_BKP_21Mar2022> GettblCensusCompleteData_BKP_21Mar2022s();
IQueryable<tblCensusCompleteData_BKP_21Mar2022> GettblCensusCompleteData_BKP_21Mar2022s(Expression<Func<tblCensusCompleteData_BKP_21Mar2022, bool>> where);
tblCensusCompleteData_BKP_21Mar2022 GettblCensusCompleteData_BKP_21Mar2022ById(int id);
void InserttblCensusCompleteData_BKP_21Mar2022(tblCensusCompleteData_BKP_21Mar2022 objtblCensusCompleteData_BKP_21Mar2022);
void InsertBulktblCensusCompleteData_BKP_21Mar2022(IEnumerable<tblCensusCompleteData_BKP_21Mar2022> objtblCensusCompleteData_BKP_21Mar2022);
void UpdatetblCensusCompleteData_BKP_21Mar2022(tblCensusCompleteData_BKP_21Mar2022 objtblCensusCompleteData_BKP_21Mar2022);
void DeletetblCensusCompleteData_BKP_21Mar2022(tblCensusCompleteData_BKP_21Mar2022 objtblCensusCompleteData_BKP_21Mar2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
