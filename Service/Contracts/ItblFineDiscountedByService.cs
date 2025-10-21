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
public interface ItblFineDiscountedByService : IDisposable
{
 IEnumerable<tblFineDiscountedBy> GettblFineDiscountedBys();
IQueryable<tblFineDiscountedBy> GettblFineDiscountedBys(Expression<Func<tblFineDiscountedBy, bool>> where);
tblFineDiscountedBy GettblFineDiscountedByById(int id);
void InserttblFineDiscountedBy(tblFineDiscountedBy objtblFineDiscountedBy);
void InsertBulktblFineDiscountedBy(IEnumerable<tblFineDiscountedBy> objtblFineDiscountedBy);
void UpdatetblFineDiscountedBy(tblFineDiscountedBy objtblFineDiscountedBy);
void DeletetblFineDiscountedBy(tblFineDiscountedBy objtblFineDiscountedBy);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
