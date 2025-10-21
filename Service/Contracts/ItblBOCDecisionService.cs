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
public interface ItblBOCDecisionService : IDisposable
{
 IEnumerable<tblBOCDecision> GettblBOCDecisions();
IQueryable<tblBOCDecision> GettblBOCDecisions(Expression<Func<tblBOCDecision, bool>> where);
tblBOCDecision GettblBOCDecisionById(int id);
void InserttblBOCDecision(tblBOCDecision objtblBOCDecision);
void InsertBulktblBOCDecision(IEnumerable<tblBOCDecision> objtblBOCDecision);
void UpdatetblBOCDecision(tblBOCDecision objtblBOCDecision);
void DeletetblBOCDecision(tblBOCDecision objtblBOCDecision);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
