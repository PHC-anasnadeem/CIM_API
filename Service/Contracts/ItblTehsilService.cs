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
public interface ItblTehsilService : IDisposable
{
 IEnumerable<tblTehsil> GettblTehsils();
IQueryable<tblTehsil> GettblTehsils(Expression<Func<tblTehsil, bool>> where);
tblTehsil GettblTehsilById(int id);
void InserttblTehsil(tblTehsil objtblTehsil);
void InsertBulktblTehsil(IEnumerable<tblTehsil> objtblTehsil);
void UpdatetblTehsil(tblTehsil objtblTehsil);
void DeletetblTehsil(tblTehsil objtblTehsil);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
