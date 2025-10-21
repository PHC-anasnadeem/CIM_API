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
public interface ItblFollowUpService : IDisposable
{
 IEnumerable<tblFollowUp> GettblFollowUps();
IQueryable<tblFollowUp> GettblFollowUps(Expression<Func<tblFollowUp, bool>> where);
tblFollowUp GettblFollowUpById(int id);
void InserttblFollowUp(tblFollowUp objtblFollowUp);
void InsertBulktblFollowUp(IEnumerable<tblFollowUp> objtblFollowUp);
void UpdatetblFollowUp(tblFollowUp objtblFollowUp);
void DeletetblFollowUp(tblFollowUp objtblFollowUp);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
