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
public interface ItblMobileSubCategoryLookupService : IDisposable
{
 IEnumerable<tblMobileSubCategoryLookup> GettblMobileSubCategoryLookups();
IQueryable<tblMobileSubCategoryLookup> GettblMobileSubCategoryLookups(Expression<Func<tblMobileSubCategoryLookup, bool>> where);
tblMobileSubCategoryLookup GettblMobileSubCategoryLookupById(int id);
void InserttblMobileSubCategoryLookup(tblMobileSubCategoryLookup objtblMobileSubCategoryLookup);
void InsertBulktblMobileSubCategoryLookup(IEnumerable<tblMobileSubCategoryLookup> objtblMobileSubCategoryLookup);
void UpdatetblMobileSubCategoryLookup(tblMobileSubCategoryLookup objtblMobileSubCategoryLookup);
void DeletetblMobileSubCategoryLookup(tblMobileSubCategoryLookup objtblMobileSubCategoryLookup);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
