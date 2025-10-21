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
public interface ItblReportsURLService : IDisposable
{
 IEnumerable<tblReportsURL> GettblReportsURLs();
IQueryable<tblReportsURL> GettblReportsURLs(Expression<Func<tblReportsURL, bool>> where);
tblReportsURL GettblReportsURLById(int id);
void InserttblReportsURL(tblReportsURL objtblReportsURL);
void InsertBulktblReportsURL(IEnumerable<tblReportsURL> objtblReportsURL);
void UpdatetblReportsURL(tblReportsURL objtblReportsURL);
void DeletetblReportsURL(tblReportsURL objtblReportsURL);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
