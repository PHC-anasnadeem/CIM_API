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
public interface ItblCaseStageService : IDisposable
{
 IEnumerable<tblCaseStage> GettblCaseStages();
IQueryable<tblCaseStage> GettblCaseStages(Expression<Func<tblCaseStage, bool>> where);
tblCaseStage GettblCaseStageById(int id);
void InserttblCaseStage(tblCaseStage objtblCaseStage);
void InsertBulktblCaseStage(IEnumerable<tblCaseStage> objtblCaseStage);
void UpdatetblCaseStage(tblCaseStage objtblCaseStage);
void DeletetblCaseStage(tblCaseStage objtblCaseStage);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
