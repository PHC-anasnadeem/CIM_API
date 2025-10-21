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
public class vw_WeeklyHearingSchedulingService : Ivw_WeeklyHearingSchedulingService
{
private readonly Ivw_WeeklyHearingSchedulingRepository _vw_WeeklyHearingSchedulingRepository;
private readonly IUnitofWork _unitOfWork;
public vw_WeeklyHearingSchedulingService(Ivw_WeeklyHearingSchedulingRepository objvw_WeeklyHearingSchedulingRepository, IUnitofWork unitOfWork)
{
 _vw_WeeklyHearingSchedulingRepository = objvw_WeeklyHearingSchedulingRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_WeeklyHearingSchedulingService Members
public IEnumerable<vw_WeeklyHearingScheduling> Getvw_WeeklyHearingSchedulings()
{
 return _vw_WeeklyHearingSchedulingRepository.GetAll();
}
public IQueryable<vw_WeeklyHearingScheduling> Getvw_WeeklyHearingSchedulings(Expression<Func<vw_WeeklyHearingScheduling, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_WeeklyHearingSchedulingRepository.GetMany(where);
}
public vw_WeeklyHearingScheduling Getvw_WeeklyHearingSchedulingById(int id)
{
 return _vw_WeeklyHearingSchedulingRepository.GetById(id);
}
public void Insertvw_WeeklyHearingScheduling(vw_WeeklyHearingScheduling objvw_WeeklyHearingScheduling)
{
_vw_WeeklyHearingSchedulingRepository.Add(objvw_WeeklyHearingScheduling);
_unitOfWork.Commit();
}
public void InsertBulkvw_WeeklyHearingScheduling(IEnumerable<vw_WeeklyHearingScheduling> objvw_WeeklyHearingScheduling)
{
foreach (var item in objvw_WeeklyHearingScheduling)
{
 _vw_WeeklyHearingSchedulingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_WeeklyHearingScheduling(vw_WeeklyHearingScheduling objvw_WeeklyHearingScheduling)
{
   _vw_WeeklyHearingSchedulingRepository.Update(objvw_WeeklyHearingScheduling);
   _unitOfWork.Commit();
 }
public void Deletevw_WeeklyHearingScheduling(vw_WeeklyHearingScheduling objvw_WeeklyHearingScheduling)
{
    _vw_WeeklyHearingSchedulingRepository.Delete(objvw_WeeklyHearingScheduling);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_WeeklyHearingSchedulingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_WeeklyHearingSchedulingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_WeeklyHearingSchedulingRepository != null)
       {
           _vw_WeeklyHearingSchedulingRepository.Dispose();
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
 ~vw_WeeklyHearingSchedulingService()
 {
     Dispose();
 }
}
}
