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
public interface ItblMobileCategoryTypeService : IDisposable
{
 IEnumerable<tblMobileCategoryType> GettblMobileCategoryTypes();
IQueryable<tblMobileCategoryType> GettblMobileCategoryTypes(Expression<Func<tblMobileCategoryType, bool>> where);
tblMobileCategoryType GettblMobileCategoryTypeById(int id);
void InserttblMobileCategoryType(tblMobileCategoryType objtblMobileCategoryType);
void InsertBulktblMobileCategoryType(IEnumerable<tblMobileCategoryType> objtblMobileCategoryType);
void UpdatetblMobileCategoryType(tblMobileCategoryType objtblMobileCategoryType);
void DeletetblMobileCategoryType(tblMobileCategoryType objtblMobileCategoryType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
