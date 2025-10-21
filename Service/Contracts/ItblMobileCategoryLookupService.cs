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
public interface ItblMobileCategoryLookupService : IDisposable
{
 IEnumerable<tblMobileCategoryLookup> GettblMobileCategoryLookups();
IQueryable<tblMobileCategoryLookup> GettblMobileCategoryLookups(Expression<Func<tblMobileCategoryLookup, bool>> where);
tblMobileCategoryLookup GettblMobileCategoryLookupById(int id);
void InserttblMobileCategoryLookup(tblMobileCategoryLookup objtblMobileCategoryLookup);
void InsertBulktblMobileCategoryLookup(IEnumerable<tblMobileCategoryLookup> objtblMobileCategoryLookup);
void UpdatetblMobileCategoryLookup(tblMobileCategoryLookup objtblMobileCategoryLookup);
void DeletetblMobileCategoryLookup(tblMobileCategoryLookup objtblMobileCategoryLookup);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
