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
public interface ItblExpertPoolService : IDisposable
{
 IEnumerable<tblExpertPool> GettblExpertPools();
IQueryable<tblExpertPool> GettblExpertPools(Expression<Func<tblExpertPool, bool>> where);
tblExpertPool GettblExpertPoolById(int id);
void InserttblExpertPool(tblExpertPool objtblExpertPool);
void InsertBulktblExpertPool(IEnumerable<tblExpertPool> objtblExpertPool);
void UpdatetblExpertPool(tblExpertPool objtblExpertPool);
void DeletetblExpertPool(tblExpertPool objtblExpertPool);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
