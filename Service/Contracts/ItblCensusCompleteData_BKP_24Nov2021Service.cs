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
public interface ItblCensusCompleteData_BKP_24Nov2021Service : IDisposable
{
 IEnumerable<tblCensusCompleteData_BKP_24Nov2021> GettblCensusCompleteData_BKP_24Nov2021s();
IQueryable<tblCensusCompleteData_BKP_24Nov2021> GettblCensusCompleteData_BKP_24Nov2021s(Expression<Func<tblCensusCompleteData_BKP_24Nov2021, bool>> where);
tblCensusCompleteData_BKP_24Nov2021 GettblCensusCompleteData_BKP_24Nov2021ById(int id);
void InserttblCensusCompleteData_BKP_24Nov2021(tblCensusCompleteData_BKP_24Nov2021 objtblCensusCompleteData_BKP_24Nov2021);
void InsertBulktblCensusCompleteData_BKP_24Nov2021(IEnumerable<tblCensusCompleteData_BKP_24Nov2021> objtblCensusCompleteData_BKP_24Nov2021);
void UpdatetblCensusCompleteData_BKP_24Nov2021(tblCensusCompleteData_BKP_24Nov2021 objtblCensusCompleteData_BKP_24Nov2021);
void DeletetblCensusCompleteData_BKP_24Nov2021(tblCensusCompleteData_BKP_24Nov2021 objtblCensusCompleteData_BKP_24Nov2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
