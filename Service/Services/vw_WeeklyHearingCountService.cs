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
public class vw_WeeklyHearingCountService : Ivw_WeeklyHearingCountService
{
private readonly Ivw_WeeklyHearingCountRepository _vw_WeeklyHearingCountRepository;
private readonly IUnitofWork _unitOfWork;
public vw_WeeklyHearingCountService(Ivw_WeeklyHearingCountRepository objvw_WeeklyHearingCountRepository, IUnitofWork unitOfWork)
{
 _vw_WeeklyHearingCountRepository = objvw_WeeklyHearingCountRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_WeeklyHearingCountService Members
public IEnumerable<vw_WeeklyHearingCount> Getvw_WeeklyHearingCounts()
{
 return _vw_WeeklyHearingCountRepository.GetAll();
}
public IQueryable<vw_WeeklyHearingCount> Getvw_WeeklyHearingCounts(Expression<Func<vw_WeeklyHearingCount, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_WeeklyHearingCountRepository.GetMany(where);
}
public vw_WeeklyHearingCount Getvw_WeeklyHearingCountById(int id)
{
 return _vw_WeeklyHearingCountRepository.GetById(id);
}
public void Insertvw_WeeklyHearingCount(vw_WeeklyHearingCount objvw_WeeklyHearingCount)
{
_vw_WeeklyHearingCountRepository.Add(objvw_WeeklyHearingCount);
_unitOfWork.Commit();
}
public void InsertBulkvw_WeeklyHearingCount(IEnumerable<vw_WeeklyHearingCount> objvw_WeeklyHearingCount)
{
foreach (var item in objvw_WeeklyHearingCount)
{
 _vw_WeeklyHearingCountRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_WeeklyHearingCount(vw_WeeklyHearingCount objvw_WeeklyHearingCount)
{
   _vw_WeeklyHearingCountRepository.Update(objvw_WeeklyHearingCount);
   _unitOfWork.Commit();
 }
public void Deletevw_WeeklyHearingCount(vw_WeeklyHearingCount objvw_WeeklyHearingCount)
{
    _vw_WeeklyHearingCountRepository.Delete(objvw_WeeklyHearingCount);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_WeeklyHearingCountRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_WeeklyHearingCountRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_WeeklyHearingCountRepository != null)
       {
           _vw_WeeklyHearingCountRepository.Dispose();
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
 ~vw_WeeklyHearingCountService()
 {
     Dispose();
 }
}
}
