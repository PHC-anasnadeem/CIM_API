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
public class tblDeRegistrationRequestService : ItblDeRegistrationRequestService
{
private readonly ItblDeRegistrationRequestRepository _tblDeRegistrationRequestRepository;
private readonly IUnitofWork _unitOfWork;
public tblDeRegistrationRequestService(ItblDeRegistrationRequestRepository objtblDeRegistrationRequestRepository, IUnitofWork unitOfWork)
{
 _tblDeRegistrationRequestRepository = objtblDeRegistrationRequestRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDeRegistrationRequestService Members
public IEnumerable<tblDeRegistrationRequest> GettblDeRegistrationRequests()
{
 return _tblDeRegistrationRequestRepository.GetAll();
}
public IQueryable<tblDeRegistrationRequest> GettblDeRegistrationRequests(Expression<Func<tblDeRegistrationRequest, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDeRegistrationRequestRepository.GetMany(where);
}
public tblDeRegistrationRequest GettblDeRegistrationRequestById(int id)
{
 return _tblDeRegistrationRequestRepository.GetById(id);
}
public void InserttblDeRegistrationRequest(tblDeRegistrationRequest objtblDeRegistrationRequest)
{
_tblDeRegistrationRequestRepository.Add(objtblDeRegistrationRequest);
_unitOfWork.Commit();
}
public void InsertBulktblDeRegistrationRequest(IEnumerable<tblDeRegistrationRequest> objtblDeRegistrationRequest)
{
foreach (var item in objtblDeRegistrationRequest)
{
 _tblDeRegistrationRequestRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDeRegistrationRequest(tblDeRegistrationRequest objtblDeRegistrationRequest)
{
   _tblDeRegistrationRequestRepository.Update(objtblDeRegistrationRequest);
   _unitOfWork.Commit();
 }
public void DeletetblDeRegistrationRequest(tblDeRegistrationRequest objtblDeRegistrationRequest)
{
    _tblDeRegistrationRequestRepository.Delete(objtblDeRegistrationRequest);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDeRegistrationRequestRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDeRegistrationRequestRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDeRegistrationRequestRepository != null)
       {
           _tblDeRegistrationRequestRepository.Dispose();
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
 ~tblDeRegistrationRequestService()
 {
     Dispose();
 }
}
}
