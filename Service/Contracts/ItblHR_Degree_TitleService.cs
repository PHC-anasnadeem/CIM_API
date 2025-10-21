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
public interface ItblHR_Degree_TitleService : IDisposable
{
 IEnumerable<tblHR_Degree_Title> GettblHR_Degree_Titles();
IQueryable<tblHR_Degree_Title> GettblHR_Degree_Titles(Expression<Func<tblHR_Degree_Title, bool>> where);
tblHR_Degree_Title GettblHR_Degree_TitleById(int id);
void InserttblHR_Degree_Title(tblHR_Degree_Title objtblHR_Degree_Title);
void InsertBulktblHR_Degree_Title(IEnumerable<tblHR_Degree_Title> objtblHR_Degree_Title);
void UpdatetblHR_Degree_Title(tblHR_Degree_Title objtblHR_Degree_Title);
void DeletetblHR_Degree_Title(tblHR_Degree_Title objtblHR_Degree_Title);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
