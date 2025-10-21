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
public interface ItblDespatchService : IDisposable
{
 IEnumerable<tblDespatch> GettblDespatchs();
IQueryable<tblDespatch> GettblDespatchs(Expression<Func<tblDespatch, bool>> where);
tblDespatch GettblDespatchById(int id);
void InserttblDespatch(tblDespatch objtblDespatch);
void InsertBulktblDespatch(IEnumerable<tblDespatch> objtblDespatch);
void UpdatetblDespatch(tblDespatch objtblDespatch);
void DeletetblDespatch(tblDespatch objtblDespatch);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
