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
public class vw_PhoneCallService : Ivw_PhoneCallService
{
private readonly Ivw_PhoneCallRepository _vw_PhoneCallRepository;
private readonly IUnitofWork _unitOfWork;
public vw_PhoneCallService(Ivw_PhoneCallRepository objvw_PhoneCallRepository, IUnitofWork unitOfWork)
{
 _vw_PhoneCallRepository = objvw_PhoneCallRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_PhoneCallService Members
public IEnumerable<vw_PhoneCall> Getvw_PhoneCalls()
{
 return _vw_PhoneCallRepository.GetAll();
}
public IQueryable<vw_PhoneCall> Getvw_PhoneCalls(Expression<Func<vw_PhoneCall, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_PhoneCallRepository.GetMany(where);
}
public vw_PhoneCall Getvw_PhoneCallById(int id)
{
 return _vw_PhoneCallRepository.GetById(id);
}
public void Insertvw_PhoneCall(vw_PhoneCall objvw_PhoneCall)
{
_vw_PhoneCallRepository.Add(objvw_PhoneCall);
_unitOfWork.Commit();
}
public void InsertBulkvw_PhoneCall(IEnumerable<vw_PhoneCall> objvw_PhoneCall)
{
foreach (var item in objvw_PhoneCall)
{
 _vw_PhoneCallRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_PhoneCall(vw_PhoneCall objvw_PhoneCall)
{
   _vw_PhoneCallRepository.Update(objvw_PhoneCall);
   _unitOfWork.Commit();
 }
public void Deletevw_PhoneCall(vw_PhoneCall objvw_PhoneCall)
{
    _vw_PhoneCallRepository.Delete(objvw_PhoneCall);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_PhoneCallRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_PhoneCallRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_PhoneCallRepository != null)
       {
           _vw_PhoneCallRepository.Dispose();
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
 ~vw_PhoneCallService()
 {
     Dispose();
 }
}
}
