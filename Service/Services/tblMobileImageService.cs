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
public class tblMobileImageService : ItblMobileImageService
{
private readonly ItblMobileImageRepository _tblMobileImageRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileImageService(ItblMobileImageRepository objtblMobileImageRepository, IUnitofWork unitOfWork)
{
 _tblMobileImageRepository = objtblMobileImageRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileImageService Members
public IEnumerable<tblMobileImage> GettblMobileImages()
{
 return _tblMobileImageRepository.GetAll();
}
public IQueryable<tblMobileImage> GettblMobileImages(Expression<Func<tblMobileImage, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileImageRepository.GetMany(where);
}
public tblMobileImage GettblMobileImageById(int id)
{
 return _tblMobileImageRepository.GetById(id);
}
public void InserttblMobileImage(tblMobileImage objtblMobileImage)
{
_tblMobileImageRepository.Add(objtblMobileImage);
_unitOfWork.Commit();
}
public void InsertBulktblMobileImage(IEnumerable<tblMobileImage> objtblMobileImage)
{
foreach (var item in objtblMobileImage)
{
 _tblMobileImageRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileImage(tblMobileImage objtblMobileImage)
{
   _tblMobileImageRepository.Update(objtblMobileImage);
   _unitOfWork.Commit();
 }
public void DeletetblMobileImage(tblMobileImage objtblMobileImage)
{
    _tblMobileImageRepository.Delete(objtblMobileImage);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileImageRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileImageRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileImageRepository != null)
       {
           _tblMobileImageRepository.Dispose();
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
 ~tblMobileImageService()
 {
     Dispose();
 }
}
}
