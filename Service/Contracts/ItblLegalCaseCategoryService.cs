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
public interface ItblLegalCaseCategoryService : IDisposable
{
 IEnumerable<tblLegalCaseCategory> GettblLegalCaseCategorys();
IQueryable<tblLegalCaseCategory> GettblLegalCaseCategorys(Expression<Func<tblLegalCaseCategory, bool>> where);
tblLegalCaseCategory GettblLegalCaseCategoryById(int id);
void InserttblLegalCaseCategory(tblLegalCaseCategory objtblLegalCaseCategory);
void InsertBulktblLegalCaseCategory(IEnumerable<tblLegalCaseCategory> objtblLegalCaseCategory);
void UpdatetblLegalCaseCategory(tblLegalCaseCategory objtblLegalCaseCategory);
void DeletetblLegalCaseCategory(tblLegalCaseCategory objtblLegalCaseCategory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
