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
public class ActivityLogService : IActivityLogService
{
private readonly IActivityLogRepository _ActivityLogRepository;
private readonly IUnitofWork _unitOfWork;
public ActivityLogService(IActivityLogRepository objActivityLogRepository, IUnitofWork unitOfWork)
{
 _ActivityLogRepository = objActivityLogRepository;
 _unitOfWork = unitOfWork;
}
#region IActivityLogService Members
public IEnumerable<ActivityLog> GetActivityLogs()
{
 return _ActivityLogRepository.GetAll();
}
public IQueryable<ActivityLog> GetActivityLogs(Expression<Func<ActivityLog, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ActivityLogRepository.GetMany(where);
}
public ActivityLog GetActivityLogById(int id)
{
 return _ActivityLogRepository.GetById(id);
}
public void InsertActivityLog(ActivityLog objActivityLog)
{
_ActivityLogRepository.Add(objActivityLog);
_unitOfWork.Commit();
}
public void InsertBulkActivityLog(IEnumerable<ActivityLog> objActivityLog)
{
foreach (var item in objActivityLog)
{
 _ActivityLogRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateActivityLog(ActivityLog objActivityLog)
{
   _ActivityLogRepository.Update(objActivityLog);
   _unitOfWork.Commit();
 }
public void DeleteActivityLog(ActivityLog objActivityLog)
{
    _ActivityLogRepository.Delete(objActivityLog);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ActivityLogRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ActivityLogRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ActivityLogRepository != null)
       {
           _ActivityLogRepository.Dispose();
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
 ~ActivityLogService()
 {
     Dispose();
 }
}
}
