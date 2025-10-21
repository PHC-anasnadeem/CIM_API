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
public class tblMobileUsers_LogService : ItblMobileUsers_LogService
{
private readonly ItblMobileUsers_LogRepository _tblMobileUsers_LogRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUsers_LogService(ItblMobileUsers_LogRepository objtblMobileUsers_LogRepository, IUnitofWork unitOfWork)
{
 _tblMobileUsers_LogRepository = objtblMobileUsers_LogRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUsers_LogService Members
public IEnumerable<tblMobileUsers_Log> GettblMobileUsers_Logs()
{
 return _tblMobileUsers_LogRepository.GetAll();
}
public IQueryable<tblMobileUsers_Log> GettblMobileUsers_Logs(Expression<Func<tblMobileUsers_Log, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUsers_LogRepository.GetMany(where);
}
public tblMobileUsers_Log GettblMobileUsers_LogById(int id)
{
 return _tblMobileUsers_LogRepository.GetById(id);
}
public void InserttblMobileUsers_Log(tblMobileUsers_Log objtblMobileUsers_Log)
{
_tblMobileUsers_LogRepository.Add(objtblMobileUsers_Log);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUsers_Log(IEnumerable<tblMobileUsers_Log> objtblMobileUsers_Log)
{
foreach (var item in objtblMobileUsers_Log)
{
 _tblMobileUsers_LogRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUsers_Log(tblMobileUsers_Log objtblMobileUsers_Log)
{
   _tblMobileUsers_LogRepository.Update(objtblMobileUsers_Log);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUsers_Log(tblMobileUsers_Log objtblMobileUsers_Log)
{
    _tblMobileUsers_LogRepository.Delete(objtblMobileUsers_Log);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUsers_LogRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUsers_LogRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUsers_LogRepository != null)
       {
           _tblMobileUsers_LogRepository.Dispose();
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
 ~tblMobileUsers_LogService()
 {
     Dispose();
 }
}
}
