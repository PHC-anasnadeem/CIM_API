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
public class vw_GetLatestPhoneCallStatusService : Ivw_GetLatestPhoneCallStatusService
{
private readonly Ivw_GetLatestPhoneCallStatusRepository _vw_GetLatestPhoneCallStatusRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetLatestPhoneCallStatusService(Ivw_GetLatestPhoneCallStatusRepository objvw_GetLatestPhoneCallStatusRepository, IUnitofWork unitOfWork)
{
 _vw_GetLatestPhoneCallStatusRepository = objvw_GetLatestPhoneCallStatusRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetLatestPhoneCallStatusService Members
public IEnumerable<vw_GetLatestPhoneCallStatus> Getvw_GetLatestPhoneCallStatuss()
{
 return _vw_GetLatestPhoneCallStatusRepository.GetAll();
}
public IQueryable<vw_GetLatestPhoneCallStatus> Getvw_GetLatestPhoneCallStatuss(Expression<Func<vw_GetLatestPhoneCallStatus, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetLatestPhoneCallStatusRepository.GetMany(where);
}
public vw_GetLatestPhoneCallStatus Getvw_GetLatestPhoneCallStatusById(int id)
{
 return _vw_GetLatestPhoneCallStatusRepository.GetById(id);
}
public void Insertvw_GetLatestPhoneCallStatus(vw_GetLatestPhoneCallStatus objvw_GetLatestPhoneCallStatus)
{
_vw_GetLatestPhoneCallStatusRepository.Add(objvw_GetLatestPhoneCallStatus);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetLatestPhoneCallStatus(IEnumerable<vw_GetLatestPhoneCallStatus> objvw_GetLatestPhoneCallStatus)
{
foreach (var item in objvw_GetLatestPhoneCallStatus)
{
 _vw_GetLatestPhoneCallStatusRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetLatestPhoneCallStatus(vw_GetLatestPhoneCallStatus objvw_GetLatestPhoneCallStatus)
{
   _vw_GetLatestPhoneCallStatusRepository.Update(objvw_GetLatestPhoneCallStatus);
   _unitOfWork.Commit();
 }
public void Deletevw_GetLatestPhoneCallStatus(vw_GetLatestPhoneCallStatus objvw_GetLatestPhoneCallStatus)
{
    _vw_GetLatestPhoneCallStatusRepository.Delete(objvw_GetLatestPhoneCallStatus);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetLatestPhoneCallStatusRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetLatestPhoneCallStatusRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetLatestPhoneCallStatusRepository != null)
       {
           _vw_GetLatestPhoneCallStatusRepository.Dispose();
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
 ~vw_GetLatestPhoneCallStatusService()
 {
     Dispose();
 }
}
}
