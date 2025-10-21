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
public class tblMobileInspectionImageService : ItblMobileInspectionImageService
{
private readonly ItblMobileInspectionImageRepository _tblMobileInspectionImageRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileInspectionImageService(ItblMobileInspectionImageRepository objtblMobileInspectionImageRepository, IUnitofWork unitOfWork)
{
 _tblMobileInspectionImageRepository = objtblMobileInspectionImageRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileInspectionImageService Members
public IEnumerable<tblMobileInspectionImage> GettblMobileInspectionImages()
{
 return _tblMobileInspectionImageRepository.GetAll();
}
public IQueryable<tblMobileInspectionImage> GettblMobileInspectionImages(Expression<Func<tblMobileInspectionImage, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileInspectionImageRepository.GetMany(where);
}
public tblMobileInspectionImage GettblMobileInspectionImageById(int id)
{
 return _tblMobileInspectionImageRepository.GetById(id);
}
public void InserttblMobileInspectionImage(tblMobileInspectionImage objtblMobileInspectionImage)
{
_tblMobileInspectionImageRepository.Add(objtblMobileInspectionImage);
_unitOfWork.Commit();
}
public void InsertBulktblMobileInspectionImage(IEnumerable<tblMobileInspectionImage> objtblMobileInspectionImage)
{
foreach (var item in objtblMobileInspectionImage)
{
 _tblMobileInspectionImageRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileInspectionImage(tblMobileInspectionImage objtblMobileInspectionImage)
{
   _tblMobileInspectionImageRepository.Update(objtblMobileInspectionImage);
   _unitOfWork.Commit();
 }
public void DeletetblMobileInspectionImage(tblMobileInspectionImage objtblMobileInspectionImage)
{
    _tblMobileInspectionImageRepository.Delete(objtblMobileInspectionImage);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileInspectionImageRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileInspectionImageRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileInspectionImageRepository != null)
       {
           _tblMobileInspectionImageRepository.Dispose();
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
 ~tblMobileInspectionImageService()
 {
     Dispose();
 }
}
}
