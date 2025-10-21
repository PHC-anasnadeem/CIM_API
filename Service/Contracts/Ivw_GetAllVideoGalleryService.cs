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
public interface Ivw_GetAllVideoGalleryService : IDisposable
{
 IEnumerable<vw_GetAllVideoGallery> Getvw_GetAllVideoGallerys();
IQueryable<vw_GetAllVideoGallery> Getvw_GetAllVideoGallerys(Expression<Func<vw_GetAllVideoGallery, bool>> where);
vw_GetAllVideoGallery Getvw_GetAllVideoGalleryById(int id);
void Insertvw_GetAllVideoGallery(vw_GetAllVideoGallery objvw_GetAllVideoGallery);
void InsertBulkvw_GetAllVideoGallery(IEnumerable<vw_GetAllVideoGallery> objvw_GetAllVideoGallery);
void Updatevw_GetAllVideoGallery(vw_GetAllVideoGallery objvw_GetAllVideoGallery);
void Deletevw_GetAllVideoGallery(vw_GetAllVideoGallery objvw_GetAllVideoGallery);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
