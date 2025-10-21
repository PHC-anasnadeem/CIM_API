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
public interface ItblCaseLitigationStageService : IDisposable
{
 IEnumerable<tblCaseLitigationStage> GettblCaseLitigationStages();
IQueryable<tblCaseLitigationStage> GettblCaseLitigationStages(Expression<Func<tblCaseLitigationStage, bool>> where);
tblCaseLitigationStage GettblCaseLitigationStageById(int id);
void InserttblCaseLitigationStage(tblCaseLitigationStage objtblCaseLitigationStage);
void InsertBulktblCaseLitigationStage(IEnumerable<tblCaseLitigationStage> objtblCaseLitigationStage);
void UpdatetblCaseLitigationStage(tblCaseLitigationStage objtblCaseLitigationStage);
void DeletetblCaseLitigationStage(tblCaseLitigationStage objtblCaseLitigationStage);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
