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
public interface ItblReg_MachineryListService : IDisposable
{
 IEnumerable<tblReg_MachineryList> GettblReg_MachineryLists();
IQueryable<tblReg_MachineryList> GettblReg_MachineryLists(Expression<Func<tblReg_MachineryList, bool>> where);
tblReg_MachineryList GettblReg_MachineryListById(int id);
void InserttblReg_MachineryList(tblReg_MachineryList objtblReg_MachineryList);
void InsertBulktblReg_MachineryList(IEnumerable<tblReg_MachineryList> objtblReg_MachineryList);
void UpdatetblReg_MachineryList(tblReg_MachineryList objtblReg_MachineryList);
void DeletetblReg_MachineryList(tblReg_MachineryList objtblReg_MachineryList);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
