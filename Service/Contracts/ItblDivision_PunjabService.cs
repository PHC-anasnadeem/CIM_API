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
public interface ItblDivision_PunjabService : IDisposable
{
 IEnumerable<tblDivision_Punjab> GettblDivision_Punjabs();
IQueryable<tblDivision_Punjab> GettblDivision_Punjabs(Expression<Func<tblDivision_Punjab, bool>> where);
tblDivision_Punjab GettblDivision_PunjabById(int id);
void InserttblDivision_Punjab(tblDivision_Punjab objtblDivision_Punjab);
void InsertBulktblDivision_Punjab(IEnumerable<tblDivision_Punjab> objtblDivision_Punjab);
void UpdatetblDivision_Punjab(tblDivision_Punjab objtblDivision_Punjab);
void DeletetblDivision_Punjab(tblDivision_Punjab objtblDivision_Punjab);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
