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
public class tblMobileFieldOfficersSealRepotsReceivingService : ItblMobileFieldOfficersSealRepotsReceivingService
{
private readonly ItblMobileFieldOfficersSealRepotsReceivingRepository _tblMobileFieldOfficersSealRepotsReceivingRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileFieldOfficersSealRepotsReceivingService(ItblMobileFieldOfficersSealRepotsReceivingRepository objtblMobileFieldOfficersSealRepotsReceivingRepository, IUnitofWork unitOfWork)
{
 _tblMobileFieldOfficersSealRepotsReceivingRepository = objtblMobileFieldOfficersSealRepotsReceivingRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileFieldOfficersSealRepotsReceivingService Members
public IEnumerable<tblMobileFieldOfficersSealRepotsReceiving> GettblMobileFieldOfficersSealRepotsReceivings()
{
 return _tblMobileFieldOfficersSealRepotsReceivingRepository.GetAll();
}
public IQueryable<tblMobileFieldOfficersSealRepotsReceiving> GettblMobileFieldOfficersSealRepotsReceivings(Expression<Func<tblMobileFieldOfficersSealRepotsReceiving, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileFieldOfficersSealRepotsReceivingRepository.GetMany(where);
}
public tblMobileFieldOfficersSealRepotsReceiving GettblMobileFieldOfficersSealRepotsReceivingById(int id)
{
 return _tblMobileFieldOfficersSealRepotsReceivingRepository.GetById(id);
}
public void InserttblMobileFieldOfficersSealRepotsReceiving(tblMobileFieldOfficersSealRepotsReceiving objtblMobileFieldOfficersSealRepotsReceiving)
{
_tblMobileFieldOfficersSealRepotsReceivingRepository.Add(objtblMobileFieldOfficersSealRepotsReceiving);
_unitOfWork.Commit();
}
public void InsertBulktblMobileFieldOfficersSealRepotsReceiving(IEnumerable<tblMobileFieldOfficersSealRepotsReceiving> objtblMobileFieldOfficersSealRepotsReceiving)
{
foreach (var item in objtblMobileFieldOfficersSealRepotsReceiving)
{
 _tblMobileFieldOfficersSealRepotsReceivingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileFieldOfficersSealRepotsReceiving(tblMobileFieldOfficersSealRepotsReceiving objtblMobileFieldOfficersSealRepotsReceiving)
{
   _tblMobileFieldOfficersSealRepotsReceivingRepository.Update(objtblMobileFieldOfficersSealRepotsReceiving);
   _unitOfWork.Commit();
 }
public void DeletetblMobileFieldOfficersSealRepotsReceiving(tblMobileFieldOfficersSealRepotsReceiving objtblMobileFieldOfficersSealRepotsReceiving)
{
    _tblMobileFieldOfficersSealRepotsReceivingRepository.Delete(objtblMobileFieldOfficersSealRepotsReceiving);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileFieldOfficersSealRepotsReceivingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileFieldOfficersSealRepotsReceivingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileFieldOfficersSealRepotsReceivingRepository != null)
       {
           _tblMobileFieldOfficersSealRepotsReceivingRepository.Dispose();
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
 ~tblMobileFieldOfficersSealRepotsReceivingService()
 {
     Dispose();
 }
}
}
