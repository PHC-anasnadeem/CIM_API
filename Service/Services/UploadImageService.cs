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
public class UploadImageService : IUploadImageService
{
private readonly IUploadImageRepository _UploadImageRepository;
private readonly IUnitofWork _unitOfWork;
public UploadImageService(IUploadImageRepository objUploadImageRepository, IUnitofWork unitOfWork)
{
 _UploadImageRepository = objUploadImageRepository;
 _unitOfWork = unitOfWork;
}
#region IUploadImageService Members
public IEnumerable<UploadImage> GetUploadImages()
{
 return _UploadImageRepository.GetAll();
}
public IQueryable<UploadImage> GetUploadImages(Expression<Func<UploadImage, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _UploadImageRepository.GetMany(where);
}
public UploadImage GetUploadImageById(int id)
{
 return _UploadImageRepository.GetById(id);
}
public void InsertUploadImage(UploadImage objUploadImage)
{
_UploadImageRepository.Add(objUploadImage);
_unitOfWork.Commit();
}
public void InsertBulkUploadImage(IEnumerable<UploadImage> objUploadImage)
{
foreach (var item in objUploadImage)
{
 _UploadImageRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateUploadImage(UploadImage objUploadImage)
{
   _UploadImageRepository.Update(objUploadImage);
   _unitOfWork.Commit();
 }
public void DeleteUploadImage(UploadImage objUploadImage)
{
    _UploadImageRepository.Delete(objUploadImage);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _UploadImageRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _UploadImageRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_UploadImageRepository != null)
       {
           _UploadImageRepository.Dispose();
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
 ~UploadImageService()
 {
     Dispose();
 }
}
}
