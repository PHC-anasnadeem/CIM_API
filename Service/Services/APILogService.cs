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
public class APILogService : IAPILogService
{
private readonly IAPILogRepository _APILogRepository;
private readonly IUnitofWork _unitOfWork;
public APILogService(IAPILogRepository objAPILogRepository, IUnitofWork unitOfWork)
{
 _APILogRepository = objAPILogRepository;
 _unitOfWork = unitOfWork;
}
#region IAPILogService Members
public IEnumerable<APILog> GetAPILogs()
{
 return _APILogRepository.GetAll();
}
public IQueryable<APILog> GetAPILogs(Expression<Func<APILog, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _APILogRepository.GetMany(where);
}
public APILog GetAPILogById(int id)
{
 return _APILogRepository.GetById(id);
}
public void InsertAPILog(APILog objAPILog)
{
_APILogRepository.Add(objAPILog);
_unitOfWork.Commit();
}
public void InsertBulkAPILog(IEnumerable<APILog> objAPILog)
{
foreach (var item in objAPILog)
{
 _APILogRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAPILog(APILog objAPILog)
{
   _APILogRepository.Update(objAPILog);
   _unitOfWork.Commit();
 }
public void DeleteAPILog(APILog objAPILog)
{
    _APILogRepository.Delete(objAPILog);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _APILogRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _APILogRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_APILogRepository != null)
       {
           _APILogRepository.Dispose();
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
 ~APILogService()
 {
     Dispose();
 }
}
}
