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
public interface ItblActionAgainstQuack_WebService : IDisposable
{
 IEnumerable<tblActionAgainstQuack_Web> GettblActionAgainstQuack_Webs();
IQueryable<tblActionAgainstQuack_Web> GettblActionAgainstQuack_Webs(Expression<Func<tblActionAgainstQuack_Web, bool>> where);
tblActionAgainstQuack_Web GettblActionAgainstQuack_WebById(int id);
void InserttblActionAgainstQuack_Web(tblActionAgainstQuack_Web objtblActionAgainstQuack_Web);
void InsertBulktblActionAgainstQuack_Web(IEnumerable<tblActionAgainstQuack_Web> objtblActionAgainstQuack_Web);
void UpdatetblActionAgainstQuack_Web(tblActionAgainstQuack_Web objtblActionAgainstQuack_Web);
void DeletetblActionAgainstQuack_Web(tblActionAgainstQuack_Web objtblActionAgainstQuack_Web);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
