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
public class tblMobileHCEImagesUploadService : ItblMobileHCEImagesUploadService
{
private readonly ItblMobileHCEImagesUploadRepository _tblMobileHCEImagesUploadRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileHCEImagesUploadService(ItblMobileHCEImagesUploadRepository objtblMobileHCEImagesUploadRepository, IUnitofWork unitOfWork)
{
 _tblMobileHCEImagesUploadRepository = objtblMobileHCEImagesUploadRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileHCEImagesUploadService Members
public IEnumerable<tblMobileHCEImagesUpload> GettblMobileHCEImagesUploads()
{
 return _tblMobileHCEImagesUploadRepository.GetAll();
}
public IQueryable<tblMobileHCEImagesUpload> GettblMobileHCEImagesUploads(Expression<Func<tblMobileHCEImagesUpload, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileHCEImagesUploadRepository.GetMany(where);
}
public tblMobileHCEImagesUpload GettblMobileHCEImagesUploadById(int id)
{
 return _tblMobileHCEImagesUploadRepository.GetById(id);
}
public void InserttblMobileHCEImagesUpload(tblMobileHCEImagesUpload objtblMobileHCEImagesUpload)
{
_tblMobileHCEImagesUploadRepository.Add(objtblMobileHCEImagesUpload);
_unitOfWork.Commit();
}
public void InsertBulktblMobileHCEImagesUpload(IEnumerable<tblMobileHCEImagesUpload> objtblMobileHCEImagesUpload)
{
foreach (var item in objtblMobileHCEImagesUpload)
{
 _tblMobileHCEImagesUploadRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileHCEImagesUpload(tblMobileHCEImagesUpload objtblMobileHCEImagesUpload)
{
   _tblMobileHCEImagesUploadRepository.Update(objtblMobileHCEImagesUpload);
   _unitOfWork.Commit();
 }
public void DeletetblMobileHCEImagesUpload(tblMobileHCEImagesUpload objtblMobileHCEImagesUpload)
{
    _tblMobileHCEImagesUploadRepository.Delete(objtblMobileHCEImagesUpload);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileHCEImagesUploadRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileHCEImagesUploadRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileHCEImagesUploadRepository != null)
       {
           _tblMobileHCEImagesUploadRepository.Dispose();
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
 ~tblMobileHCEImagesUploadService()
 {
     Dispose();
 }
}
}
