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
public interface ItblPhoneCalls_WebService : IDisposable
{
 IEnumerable<tblPhoneCalls_Web> GettblPhoneCalls_Webs();
IQueryable<tblPhoneCalls_Web> GettblPhoneCalls_Webs(Expression<Func<tblPhoneCalls_Web, bool>> where);
tblPhoneCalls_Web GettblPhoneCalls_WebById(int id);
void InserttblPhoneCalls_Web(tblPhoneCalls_Web objtblPhoneCalls_Web);
void InsertBulktblPhoneCalls_Web(IEnumerable<tblPhoneCalls_Web> objtblPhoneCalls_Web);
void UpdatetblPhoneCalls_Web(tblPhoneCalls_Web objtblPhoneCalls_Web);
void DeletetblPhoneCalls_Web(tblPhoneCalls_Web objtblPhoneCalls_Web);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
