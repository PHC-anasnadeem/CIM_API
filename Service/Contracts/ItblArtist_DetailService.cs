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
public interface ItblArtist_DetailService : IDisposable
{
 IEnumerable<tblArtist_Detail> GettblArtist_Details();
IQueryable<tblArtist_Detail> GettblArtist_Details(Expression<Func<tblArtist_Detail, bool>> where);
tblArtist_Detail GettblArtist_DetailById(int id);
void InserttblArtist_Detail(tblArtist_Detail objtblArtist_Detail);
void InsertBulktblArtist_Detail(IEnumerable<tblArtist_Detail> objtblArtist_Detail);
void UpdatetblArtist_Detail(tblArtist_Detail objtblArtist_Detail);
void DeletetblArtist_Detail(tblArtist_Detail objtblArtist_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
