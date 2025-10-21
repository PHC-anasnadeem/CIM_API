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
public interface ItblCounselService : IDisposable
{
 IEnumerable<tblCounsel> GettblCounsels();
IQueryable<tblCounsel> GettblCounsels(Expression<Func<tblCounsel, bool>> where);
tblCounsel GettblCounselById(int id);
void InserttblCounsel(tblCounsel objtblCounsel);
void InsertBulktblCounsel(IEnumerable<tblCounsel> objtblCounsel);
void UpdatetblCounsel(tblCounsel objtblCounsel);
void DeletetblCounsel(tblCounsel objtblCounsel);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
