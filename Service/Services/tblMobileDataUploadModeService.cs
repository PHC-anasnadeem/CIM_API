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
public class tblMobileDataUploadModeService : ItblMobileDataUploadModeService
{
private readonly ItblMobileDataUploadModeRepository _tblMobileDataUploadModeRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileDataUploadModeService(ItblMobileDataUploadModeRepository objtblMobileDataUploadModeRepository, IUnitofWork unitOfWork)
{
 _tblMobileDataUploadModeRepository = objtblMobileDataUploadModeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileDataUploadModeService Members
public IEnumerable<tblMobileDataUploadMode> GettblMobileDataUploadModes()
{
 return _tblMobileDataUploadModeRepository.GetAll();
}
public IQueryable<tblMobileDataUploadMode> GettblMobileDataUploadModes(Expression<Func<tblMobileDataUploadMode, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileDataUploadModeRepository.GetMany(where);
}
public tblMobileDataUploadMode GettblMobileDataUploadModeById(int id)
{
 return _tblMobileDataUploadModeRepository.GetById(id);
}
public void InserttblMobileDataUploadMode(tblMobileDataUploadMode objtblMobileDataUploadMode)
{
_tblMobileDataUploadModeRepository.Add(objtblMobileDataUploadMode);
_unitOfWork.Commit();
}
public void InsertBulktblMobileDataUploadMode(IEnumerable<tblMobileDataUploadMode> objtblMobileDataUploadMode)
{
foreach (var item in objtblMobileDataUploadMode)
{
 _tblMobileDataUploadModeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileDataUploadMode(tblMobileDataUploadMode objtblMobileDataUploadMode)
{
   _tblMobileDataUploadModeRepository.Update(objtblMobileDataUploadMode);
   _unitOfWork.Commit();
 }
public void DeletetblMobileDataUploadMode(tblMobileDataUploadMode objtblMobileDataUploadMode)
{
    _tblMobileDataUploadModeRepository.Delete(objtblMobileDataUploadMode);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileDataUploadModeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileDataUploadModeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileDataUploadModeRepository != null)
       {
           _tblMobileDataUploadModeRepository.Dispose();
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
 ~tblMobileDataUploadModeService()
 {
     Dispose();
 }
}
}
