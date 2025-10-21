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
public interface ItblNewsEventYearService : IDisposable
{
 IEnumerable<tblNewsEventYear> GettblNewsEventYears();
IQueryable<tblNewsEventYear> GettblNewsEventYears(Expression<Func<tblNewsEventYear, bool>> where);
tblNewsEventYear GettblNewsEventYearById(int id);
void InserttblNewsEventYear(tblNewsEventYear objtblNewsEventYear);
void InsertBulktblNewsEventYear(IEnumerable<tblNewsEventYear> objtblNewsEventYear);
void UpdatetblNewsEventYear(tblNewsEventYear objtblNewsEventYear);
void DeletetblNewsEventYear(tblNewsEventYear objtblNewsEventYear);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
