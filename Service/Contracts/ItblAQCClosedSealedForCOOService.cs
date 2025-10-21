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
public interface ItblAQCClosedSealedForCOOService : IDisposable
{
 IEnumerable<tblAQCClosedSealedForCOO> GettblAQCClosedSealedForCOOs();
IQueryable<tblAQCClosedSealedForCOO> GettblAQCClosedSealedForCOOs(Expression<Func<tblAQCClosedSealedForCOO, bool>> where);
tblAQCClosedSealedForCOO GettblAQCClosedSealedForCOOById(int id);
void InserttblAQCClosedSealedForCOO(tblAQCClosedSealedForCOO objtblAQCClosedSealedForCOO);
void InsertBulktblAQCClosedSealedForCOO(IEnumerable<tblAQCClosedSealedForCOO> objtblAQCClosedSealedForCOO);
void UpdatetblAQCClosedSealedForCOO(tblAQCClosedSealedForCOO objtblAQCClosedSealedForCOO);
void DeletetblAQCClosedSealedForCOO(tblAQCClosedSealedForCOO objtblAQCClosedSealedForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
