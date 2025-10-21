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
public interface ItblFileEnteredStatuService : IDisposable
{
 IEnumerable<tblFileEnteredStatu> GettblFileEnteredStatus();
IQueryable<tblFileEnteredStatu> GettblFileEnteredStatus(Expression<Func<tblFileEnteredStatu, bool>> where);
tblFileEnteredStatu GettblFileEnteredStatuById(int id);
void InserttblFileEnteredStatu(tblFileEnteredStatu objtblFileEnteredStatu);
void InsertBulktblFileEnteredStatu(IEnumerable<tblFileEnteredStatu> objtblFileEnteredStatu);
void UpdatetblFileEnteredStatu(tblFileEnteredStatu objtblFileEnteredStatu);
void DeletetblFileEnteredStatu(tblFileEnteredStatu objtblFileEnteredStatu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
