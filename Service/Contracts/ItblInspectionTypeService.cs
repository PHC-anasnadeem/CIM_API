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
public interface ItblInspectionTypeService : IDisposable
{
 IEnumerable<tblInspectionType> GettblInspectionTypes();
IQueryable<tblInspectionType> GettblInspectionTypes(Expression<Func<tblInspectionType, bool>> where);
tblInspectionType GettblInspectionTypeById(int id);
void InserttblInspectionType(tblInspectionType objtblInspectionType);
void InsertBulktblInspectionType(IEnumerable<tblInspectionType> objtblInspectionType);
void UpdatetblInspectionType(tblInspectionType objtblInspectionType);
void DeletetblInspectionType(tblInspectionType objtblInspectionType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
