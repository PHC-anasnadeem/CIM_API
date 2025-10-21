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
public interface ItblFacilitatorMainService : IDisposable
{
 IEnumerable<tblFacilitatorMain> GettblFacilitatorMains();
IQueryable<tblFacilitatorMain> GettblFacilitatorMains(Expression<Func<tblFacilitatorMain, bool>> where);
tblFacilitatorMain GettblFacilitatorMainById(int id);
void InserttblFacilitatorMain(tblFacilitatorMain objtblFacilitatorMain);
void InsertBulktblFacilitatorMain(IEnumerable<tblFacilitatorMain> objtblFacilitatorMain);
void UpdatetblFacilitatorMain(tblFacilitatorMain objtblFacilitatorMain);
void DeletetblFacilitatorMain(tblFacilitatorMain objtblFacilitatorMain);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
