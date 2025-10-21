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
public interface ItblComplaint_MultiRecService : IDisposable
{
 IEnumerable<tblComplaint_MultiRec> GettblComplaint_MultiRecs();
IQueryable<tblComplaint_MultiRec> GettblComplaint_MultiRecs(Expression<Func<tblComplaint_MultiRec, bool>> where);
tblComplaint_MultiRec GettblComplaint_MultiRecById(int id);
void InserttblComplaint_MultiRec(tblComplaint_MultiRec objtblComplaint_MultiRec);
void InsertBulktblComplaint_MultiRec(IEnumerable<tblComplaint_MultiRec> objtblComplaint_MultiRec);
void UpdatetblComplaint_MultiRec(tblComplaint_MultiRec objtblComplaint_MultiRec);
void DeletetblComplaint_MultiRec(tblComplaint_MultiRec objtblComplaint_MultiRec);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
