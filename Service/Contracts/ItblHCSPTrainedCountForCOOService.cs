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
public interface ItblHCSPTrainedCountForCOOService : IDisposable
{
 IEnumerable<tblHCSPTrainedCountForCOO> GettblHCSPTrainedCountForCOOs();
IQueryable<tblHCSPTrainedCountForCOO> GettblHCSPTrainedCountForCOOs(Expression<Func<tblHCSPTrainedCountForCOO, bool>> where);
tblHCSPTrainedCountForCOO GettblHCSPTrainedCountForCOOById(int id);
void InserttblHCSPTrainedCountForCOO(tblHCSPTrainedCountForCOO objtblHCSPTrainedCountForCOO);
void InsertBulktblHCSPTrainedCountForCOO(IEnumerable<tblHCSPTrainedCountForCOO> objtblHCSPTrainedCountForCOO);
void UpdatetblHCSPTrainedCountForCOO(tblHCSPTrainedCountForCOO objtblHCSPTrainedCountForCOO);
void DeletetblHCSPTrainedCountForCOO(tblHCSPTrainedCountForCOO objtblHCSPTrainedCountForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
