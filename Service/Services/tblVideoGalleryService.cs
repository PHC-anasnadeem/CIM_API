using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class tblVideoGalleryService : ItblVideoGalleryService
{
private readonly ItblVideoGalleryRepository _tblVideoGalleryRepository;
private readonly IUnitofWork _unitOfWork;
public tblVideoGalleryService(ItblVideoGalleryRepository objtblVideoGalleryRepository, IUnitofWork unitOfWork)
{
 _tblVideoGalleryRepository = objtblVideoGalleryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblVideoGalleryService Members
public IEnumerable<tblVideoGallery> GettblVideoGallerys()
{
 return _tblVideoGalleryRepository.GetAll();
}
public IQueryable<tblVideoGallery> GettblVideoGallerys(Expression<Func<tblVideoGallery, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblVideoGalleryRepository.GetMany(where);
}
public tblVideoGallery GettblVideoGalleryById(int id)
{
 return _tblVideoGalleryRepository.GetById(id);
}
public void InserttblVideoGallery(tblVideoGallery objtblVideoGallery)
{
_tblVideoGalleryRepository.Add(objtblVideoGallery);
_unitOfWork.Commit();
}
public void InsertBulktblVideoGallery(IEnumerable<tblVideoGallery> objtblVideoGallery)
{
foreach (var item in objtblVideoGallery)
{
 _tblVideoGalleryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblVideoGallery(tblVideoGallery objtblVideoGallery)
{
   _tblVideoGalleryRepository.Update(objtblVideoGallery);
   _unitOfWork.Commit();
 }
public void DeletetblVideoGallery(tblVideoGallery objtblVideoGallery)
{
    _tblVideoGalleryRepository.Delete(objtblVideoGallery);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblVideoGalleryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblVideoGalleryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblVideoGalleryRepository != null)
       {
           _tblVideoGalleryRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~tblVideoGalleryService()
 {
     Dispose();
 }
}
}
