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
public interface ItblMobileSealedForCOOService : IDisposable
{
 IEnumerable<tblMobileSealedForCOO> GettblMobileSealedForCOOs();
IQueryable<tblMobileSealedForCOO> GettblMobileSealedForCOOs(Expression<Func<tblMobileSealedForCOO, bool>> where);
tblMobileSealedForCOO GettblMobileSealedForCOOById(int id);
void InserttblMobileSealedForCOO(tblMobileSealedForCOO objtblMobileSealedForCOO);
void InsertBulktblMobileSealedForCOO(IEnumerable<tblMobileSealedForCOO> objtblMobileSealedForCOO);
void UpdatetblMobileSealedForCOO(tblMobileSealedForCOO objtblMobileSealedForCOO);
void DeletetblMobileSealedForCOO(tblMobileSealedForCOO objtblMobileSealedForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
