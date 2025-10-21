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
public interface ItblphcRegNumIsDeletedService : IDisposable
{
 IEnumerable<tblphcRegNumIsDeleted> GettblphcRegNumIsDeleteds();
IQueryable<tblphcRegNumIsDeleted> GettblphcRegNumIsDeleteds(Expression<Func<tblphcRegNumIsDeleted, bool>> where);
tblphcRegNumIsDeleted GettblphcRegNumIsDeletedById(int id);
void InserttblphcRegNumIsDeleted(tblphcRegNumIsDeleted objtblphcRegNumIsDeleted);
void InsertBulktblphcRegNumIsDeleted(IEnumerable<tblphcRegNumIsDeleted> objtblphcRegNumIsDeleted);
void UpdatetblphcRegNumIsDeleted(tblphcRegNumIsDeleted objtblphcRegNumIsDeleted);
void DeletetblphcRegNumIsDeleted(tblphcRegNumIsDeleted objtblphcRegNumIsDeleted);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
