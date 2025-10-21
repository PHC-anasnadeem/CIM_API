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
public interface ItblphcRegNumNotDeletedService : IDisposable
{
 IEnumerable<tblphcRegNumNotDeleted> GettblphcRegNumNotDeleteds();
IQueryable<tblphcRegNumNotDeleted> GettblphcRegNumNotDeleteds(Expression<Func<tblphcRegNumNotDeleted, bool>> where);
tblphcRegNumNotDeleted GettblphcRegNumNotDeletedById(int id);
void InserttblphcRegNumNotDeleted(tblphcRegNumNotDeleted objtblphcRegNumNotDeleted);
void InsertBulktblphcRegNumNotDeleted(IEnumerable<tblphcRegNumNotDeleted> objtblphcRegNumNotDeleted);
void UpdatetblphcRegNumNotDeleted(tblphcRegNumNotDeleted objtblphcRegNumNotDeleted);
void DeletetblphcRegNumNotDeleted(tblphcRegNumNotDeleted objtblphcRegNumNotDeleted);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
