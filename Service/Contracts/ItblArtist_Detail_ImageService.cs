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
public interface ItblArtist_Detail_ImageService : IDisposable
{
 IEnumerable<tblArtist_Detail_Image> GettblArtist_Detail_Images();
IQueryable<tblArtist_Detail_Image> GettblArtist_Detail_Images(Expression<Func<tblArtist_Detail_Image, bool>> where);
tblArtist_Detail_Image GettblArtist_Detail_ImageById(int id);
void InserttblArtist_Detail_Image(tblArtist_Detail_Image objtblArtist_Detail_Image);
void InsertBulktblArtist_Detail_Image(IEnumerable<tblArtist_Detail_Image> objtblArtist_Detail_Image);
void UpdatetblArtist_Detail_Image(tblArtist_Detail_Image objtblArtist_Detail_Image);
void DeletetblArtist_Detail_Image(tblArtist_Detail_Image objtblArtist_Detail_Image);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
