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
public interface ItblModuleService : IDisposable
{
 IEnumerable<tblModule> GettblModules();
IQueryable<tblModule> GettblModules(Expression<Func<tblModule, bool>> where);
tblModule GettblModuleById(int id);
void InserttblModule(tblModule objtblModule);
void InsertBulktblModule(IEnumerable<tblModule> objtblModule);
void UpdatetblModule(tblModule objtblModule);
void DeletetblModule(tblModule objtblModule);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
