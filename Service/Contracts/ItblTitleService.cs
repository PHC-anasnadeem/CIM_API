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
public interface ItblTitleService : IDisposable
{
 IEnumerable<tblTitle> GettblTitles();
IQueryable<tblTitle> GettblTitles(Expression<Func<tblTitle, bool>> where);
tblTitle GettblTitleById(int id);
void InserttblTitle(tblTitle objtblTitle);
void InsertBulktblTitle(IEnumerable<tblTitle> objtblTitle);
void UpdatetblTitle(tblTitle objtblTitle);
void DeletetblTitle(tblTitle objtblTitle);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
