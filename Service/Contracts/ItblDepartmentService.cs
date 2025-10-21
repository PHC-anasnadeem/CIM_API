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
public interface ItblDepartmentService : IDisposable
{
 IEnumerable<tblDepartment> GettblDepartments();
IQueryable<tblDepartment> GettblDepartments(Expression<Func<tblDepartment, bool>> where);
tblDepartment GettblDepartmentById(int id);
void InserttblDepartment(tblDepartment objtblDepartment);
void InsertBulktblDepartment(IEnumerable<tblDepartment> objtblDepartment);
void UpdatetblDepartment(tblDepartment objtblDepartment);
void DeletetblDepartment(tblDepartment objtblDepartment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
