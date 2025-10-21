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
public interface ItblAQCFunctionalSealedForCOOService : IDisposable
{
 IEnumerable<tblAQCFunctionalSealedForCOO> GettblAQCFunctionalSealedForCOOs();
IQueryable<tblAQCFunctionalSealedForCOO> GettblAQCFunctionalSealedForCOOs(Expression<Func<tblAQCFunctionalSealedForCOO, bool>> where);
tblAQCFunctionalSealedForCOO GettblAQCFunctionalSealedForCOOById(int id);
void InserttblAQCFunctionalSealedForCOO(tblAQCFunctionalSealedForCOO objtblAQCFunctionalSealedForCOO);
void InsertBulktblAQCFunctionalSealedForCOO(IEnumerable<tblAQCFunctionalSealedForCOO> objtblAQCFunctionalSealedForCOO);
void UpdatetblAQCFunctionalSealedForCOO(tblAQCFunctionalSealedForCOO objtblAQCFunctionalSealedForCOO);
void DeletetblAQCFunctionalSealedForCOO(tblAQCFunctionalSealedForCOO objtblAQCFunctionalSealedForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
