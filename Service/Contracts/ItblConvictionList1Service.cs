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
public interface ItblConvictionList1Service : IDisposable
{
 IEnumerable<tblConvictionList1> GettblConvictionList1s();
IQueryable<tblConvictionList1> GettblConvictionList1s(Expression<Func<tblConvictionList1, bool>> where);
tblConvictionList1 GettblConvictionList1ById(int id);
void InserttblConvictionList1(tblConvictionList1 objtblConvictionList1);
void InsertBulktblConvictionList1(IEnumerable<tblConvictionList1> objtblConvictionList1);
void UpdatetblConvictionList1(tblConvictionList1 objtblConvictionList1);
void DeletetblConvictionList1(tblConvictionList1 objtblConvictionList1);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
