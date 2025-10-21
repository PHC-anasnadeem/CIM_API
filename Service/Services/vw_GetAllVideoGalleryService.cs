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
public class vw_GetAllVideoGalleryService : Ivw_GetAllVideoGalleryService
{
private readonly Ivw_GetAllVideoGalleryRepository _vw_GetAllVideoGalleryRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllVideoGalleryService(Ivw_GetAllVideoGalleryRepository objvw_GetAllVideoGalleryRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllVideoGalleryRepository = objvw_GetAllVideoGalleryRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllVideoGalleryService Members
public IEnumerable<vw_GetAllVideoGallery> Getvw_GetAllVideoGallerys()
{
 return _vw_GetAllVideoGalleryRepository.GetAll();
}
public IQueryable<vw_GetAllVideoGallery> Getvw_GetAllVideoGallerys(Expression<Func<vw_GetAllVideoGallery, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllVideoGalleryRepository.GetMany(where);
}
public vw_GetAllVideoGallery Getvw_GetAllVideoGalleryById(int id)
{
 return _vw_GetAllVideoGalleryRepository.GetById(id);
}
public void Insertvw_GetAllVideoGallery(vw_GetAllVideoGallery objvw_GetAllVideoGallery)
{
_vw_GetAllVideoGalleryRepository.Add(objvw_GetAllVideoGallery);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllVideoGallery(IEnumerable<vw_GetAllVideoGallery> objvw_GetAllVideoGallery)
{
foreach (var item in objvw_GetAllVideoGallery)
{
 _vw_GetAllVideoGalleryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllVideoGallery(vw_GetAllVideoGallery objvw_GetAllVideoGallery)
{
   _vw_GetAllVideoGalleryRepository.Update(objvw_GetAllVideoGallery);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllVideoGallery(vw_GetAllVideoGallery objvw_GetAllVideoGallery)
{
    _vw_GetAllVideoGalleryRepository.Delete(objvw_GetAllVideoGallery);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllVideoGalleryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllVideoGalleryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllVideoGalleryRepository != null)
       {
           _vw_GetAllVideoGalleryRepository.Dispose();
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
 ~vw_GetAllVideoGalleryService()
 {
     Dispose();
 }
}
}
