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
public class tblAQCBulkUpload_LOGService : ItblAQCBulkUpload_LOGService
{
private readonly ItblAQCBulkUpload_LOGRepository _tblAQCBulkUpload_LOGRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCBulkUpload_LOGService(ItblAQCBulkUpload_LOGRepository objtblAQCBulkUpload_LOGRepository, IUnitofWork unitOfWork)
{
 _tblAQCBulkUpload_LOGRepository = objtblAQCBulkUpload_LOGRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCBulkUpload_LOGService Members
public IEnumerable<tblAQCBulkUpload_LOG> GettblAQCBulkUpload_LOGs()
{
 return _tblAQCBulkUpload_LOGRepository.GetAll();
}
public IQueryable<tblAQCBulkUpload_LOG> GettblAQCBulkUpload_LOGs(Expression<Func<tblAQCBulkUpload_LOG, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCBulkUpload_LOGRepository.GetMany(where);
}
public tblAQCBulkUpload_LOG GettblAQCBulkUpload_LOGById(int id)
{
 return _tblAQCBulkUpload_LOGRepository.GetById(id);
}
public void InserttblAQCBulkUpload_LOG(tblAQCBulkUpload_LOG objtblAQCBulkUpload_LOG)
{
_tblAQCBulkUpload_LOGRepository.Add(objtblAQCBulkUpload_LOG);
_unitOfWork.Commit();
}
public void InsertBulktblAQCBulkUpload_LOG(IEnumerable<tblAQCBulkUpload_LOG> objtblAQCBulkUpload_LOG)
{
foreach (var item in objtblAQCBulkUpload_LOG)
{
 _tblAQCBulkUpload_LOGRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCBulkUpload_LOG(tblAQCBulkUpload_LOG objtblAQCBulkUpload_LOG)
{
   _tblAQCBulkUpload_LOGRepository.Update(objtblAQCBulkUpload_LOG);
   _unitOfWork.Commit();
 }
public void DeletetblAQCBulkUpload_LOG(tblAQCBulkUpload_LOG objtblAQCBulkUpload_LOG)
{
    _tblAQCBulkUpload_LOGRepository.Delete(objtblAQCBulkUpload_LOG);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCBulkUpload_LOGRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCBulkUpload_LOGRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCBulkUpload_LOGRepository != null)
       {
           _tblAQCBulkUpload_LOGRepository.Dispose();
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
 ~tblAQCBulkUpload_LOGService()
 {
     Dispose();
 }
}
}
