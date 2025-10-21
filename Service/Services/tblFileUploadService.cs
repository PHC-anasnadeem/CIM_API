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
public class tblFileUploadService : ItblFileUploadService
{
private readonly ItblFileUploadRepository _tblFileUploadRepository;
private readonly IUnitofWork _unitOfWork;
public tblFileUploadService(ItblFileUploadRepository objtblFileUploadRepository, IUnitofWork unitOfWork)
{
 _tblFileUploadRepository = objtblFileUploadRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFileUploadService Members
public IEnumerable<tblFileUpload> GettblFileUploads()
{
 return _tblFileUploadRepository.GetAll();
}
public IQueryable<tblFileUpload> GettblFileUploads(Expression<Func<tblFileUpload, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFileUploadRepository.GetMany(where);
}
public tblFileUpload GettblFileUploadById(int id)
{
 return _tblFileUploadRepository.GetById(id);
}
public void InserttblFileUpload(tblFileUpload objtblFileUpload)
{
_tblFileUploadRepository.Add(objtblFileUpload);
_unitOfWork.Commit();
}
public void InsertBulktblFileUpload(IEnumerable<tblFileUpload> objtblFileUpload)
{
foreach (var item in objtblFileUpload)
{
 _tblFileUploadRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFileUpload(tblFileUpload objtblFileUpload)
{
   _tblFileUploadRepository.Update(objtblFileUpload);
   _unitOfWork.Commit();
 }
public void DeletetblFileUpload(tblFileUpload objtblFileUpload)
{
    _tblFileUploadRepository.Delete(objtblFileUpload);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFileUploadRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFileUploadRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFileUploadRepository != null)
       {
           _tblFileUploadRepository.Dispose();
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
 ~tblFileUploadService()
 {
     Dispose();
 }
}
}
