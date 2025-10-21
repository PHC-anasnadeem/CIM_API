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
public interface ItblBOCFinalActionService : IDisposable
{
 IEnumerable<tblBOCFinalAction> GettblBOCFinalActions();
IQueryable<tblBOCFinalAction> GettblBOCFinalActions(Expression<Func<tblBOCFinalAction, bool>> where);
tblBOCFinalAction GettblBOCFinalActionById(int id);
void InserttblBOCFinalAction(tblBOCFinalAction objtblBOCFinalAction);
void InsertBulktblBOCFinalAction(IEnumerable<tblBOCFinalAction> objtblBOCFinalAction);
void UpdatetblBOCFinalAction(tblBOCFinalAction objtblBOCFinalAction);
void DeletetblBOCFinalAction(tblBOCFinalAction objtblBOCFinalAction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
