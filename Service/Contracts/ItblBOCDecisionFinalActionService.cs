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
public interface ItblBOCDecisionFinalActionService : IDisposable
{
 IEnumerable<tblBOCDecisionFinalAction> GettblBOCDecisionFinalActions();
IQueryable<tblBOCDecisionFinalAction> GettblBOCDecisionFinalActions(Expression<Func<tblBOCDecisionFinalAction, bool>> where);
tblBOCDecisionFinalAction GettblBOCDecisionFinalActionById(int id);
void InserttblBOCDecisionFinalAction(tblBOCDecisionFinalAction objtblBOCDecisionFinalAction);
void InsertBulktblBOCDecisionFinalAction(IEnumerable<tblBOCDecisionFinalAction> objtblBOCDecisionFinalAction);
void UpdatetblBOCDecisionFinalAction(tblBOCDecisionFinalAction objtblBOCDecisionFinalAction);
void DeletetblBOCDecisionFinalAction(tblBOCDecisionFinalAction objtblBOCDecisionFinalAction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
