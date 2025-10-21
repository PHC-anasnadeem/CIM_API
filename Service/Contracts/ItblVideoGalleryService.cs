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
public interface ItblVideoGalleryService : IDisposable
{
 IEnumerable<tblVideoGallery> GettblVideoGallerys();
IQueryable<tblVideoGallery> GettblVideoGallerys(Expression<Func<tblVideoGallery, bool>> where);
tblVideoGallery GettblVideoGalleryById(int id);
void InserttblVideoGallery(tblVideoGallery objtblVideoGallery);
void InsertBulktblVideoGallery(IEnumerable<tblVideoGallery> objtblVideoGallery);
void UpdatetblVideoGallery(tblVideoGallery objtblVideoGallery);
void DeletetblVideoGallery(tblVideoGallery objtblVideoGallery);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
