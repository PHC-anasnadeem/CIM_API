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
public interface ItblAQCNotSealedForCOOService : IDisposable
{
 IEnumerable<tblAQCNotSealedForCOO> GettblAQCNotSealedForCOOs();
IQueryable<tblAQCNotSealedForCOO> GettblAQCNotSealedForCOOs(Expression<Func<tblAQCNotSealedForCOO, bool>> where);
tblAQCNotSealedForCOO GettblAQCNotSealedForCOOById(int id);
void InserttblAQCNotSealedForCOO(tblAQCNotSealedForCOO objtblAQCNotSealedForCOO);
void InsertBulktblAQCNotSealedForCOO(IEnumerable<tblAQCNotSealedForCOO> objtblAQCNotSealedForCOO);
void UpdatetblAQCNotSealedForCOO(tblAQCNotSealedForCOO objtblAQCNotSealedForCOO);
void DeletetblAQCNotSealedForCOO(tblAQCNotSealedForCOO objtblAQCNotSealedForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
