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
public interface ItblComplaint_finalDecisionService : IDisposable
{
 IEnumerable<tblComplaint_finalDecision> GettblComplaint_finalDecisions();
IQueryable<tblComplaint_finalDecision> GettblComplaint_finalDecisions(Expression<Func<tblComplaint_finalDecision, bool>> where);
tblComplaint_finalDecision GettblComplaint_finalDecisionById(int id);
void InserttblComplaint_finalDecision(tblComplaint_finalDecision objtblComplaint_finalDecision);
void InsertBulktblComplaint_finalDecision(IEnumerable<tblComplaint_finalDecision> objtblComplaint_finalDecision);
void UpdatetblComplaint_finalDecision(tblComplaint_finalDecision objtblComplaint_finalDecision);
void DeletetblComplaint_finalDecision(tblComplaint_finalDecision objtblComplaint_finalDecision);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
