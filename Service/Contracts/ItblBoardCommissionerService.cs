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
public interface ItblBoardCommissionerService : IDisposable
{
 IEnumerable<tblBoardCommissioner> GettblBoardCommissioners();
IQueryable<tblBoardCommissioner> GettblBoardCommissioners(Expression<Func<tblBoardCommissioner, bool>> where);
tblBoardCommissioner GettblBoardCommissionerById(int id);
void InserttblBoardCommissioner(tblBoardCommissioner objtblBoardCommissioner);
void InsertBulktblBoardCommissioner(IEnumerable<tblBoardCommissioner> objtblBoardCommissioner);
void UpdatetblBoardCommissioner(tblBoardCommissioner objtblBoardCommissioner);
void DeletetblBoardCommissioner(tblBoardCommissioner objtblBoardCommissioner);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
