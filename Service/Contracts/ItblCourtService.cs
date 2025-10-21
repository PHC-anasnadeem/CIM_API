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
public interface ItblCourtService : IDisposable
{
 IEnumerable<tblCourt> GettblCourts();
IQueryable<tblCourt> GettblCourts(Expression<Func<tblCourt, bool>> where);
tblCourt GettblCourtById(int id);
void InserttblCourt(tblCourt objtblCourt);
void InsertBulktblCourt(IEnumerable<tblCourt> objtblCourt);
void UpdatetblCourt(tblCourt objtblCourt);
void DeletetblCourt(tblCourt objtblCourt);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
