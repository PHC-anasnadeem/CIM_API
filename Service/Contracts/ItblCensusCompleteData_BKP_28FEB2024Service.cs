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
public interface ItblCensusCompleteData_BKP_28FEB2024Service : IDisposable
{
 IEnumerable<tblCensusCompleteData_BKP_28FEB2024> GettblCensusCompleteData_BKP_28FEB2024s();
IQueryable<tblCensusCompleteData_BKP_28FEB2024> GettblCensusCompleteData_BKP_28FEB2024s(Expression<Func<tblCensusCompleteData_BKP_28FEB2024, bool>> where);
tblCensusCompleteData_BKP_28FEB2024 GettblCensusCompleteData_BKP_28FEB2024ById(int id);
void InserttblCensusCompleteData_BKP_28FEB2024(tblCensusCompleteData_BKP_28FEB2024 objtblCensusCompleteData_BKP_28FEB2024);
void InsertBulktblCensusCompleteData_BKP_28FEB2024(IEnumerable<tblCensusCompleteData_BKP_28FEB2024> objtblCensusCompleteData_BKP_28FEB2024);
void UpdatetblCensusCompleteData_BKP_28FEB2024(tblCensusCompleteData_BKP_28FEB2024 objtblCensusCompleteData_BKP_28FEB2024);
void DeletetblCensusCompleteData_BKP_28FEB2024(tblCensusCompleteData_BKP_28FEB2024 objtblCensusCompleteData_BKP_28FEB2024);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
