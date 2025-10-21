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
public interface ItblOrg_Type_newschemeService : IDisposable
{
 IEnumerable<tblOrg_Type_newscheme> GettblOrg_Type_newschemes();
IQueryable<tblOrg_Type_newscheme> GettblOrg_Type_newschemes(Expression<Func<tblOrg_Type_newscheme, bool>> where);
tblOrg_Type_newscheme GettblOrg_Type_newschemeById(int id);
void InserttblOrg_Type_newscheme(tblOrg_Type_newscheme objtblOrg_Type_newscheme);
void InsertBulktblOrg_Type_newscheme(IEnumerable<tblOrg_Type_newscheme> objtblOrg_Type_newscheme);
void UpdatetblOrg_Type_newscheme(tblOrg_Type_newscheme objtblOrg_Type_newscheme);
void DeletetblOrg_Type_newscheme(tblOrg_Type_newscheme objtblOrg_Type_newscheme);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
