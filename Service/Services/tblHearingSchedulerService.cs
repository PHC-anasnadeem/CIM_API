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
public class tblHearingSchedulerService : ItblHearingSchedulerService
{
private readonly ItblHearingSchedulerRepository _tblHearingSchedulerRepository;
private readonly IUnitofWork _unitOfWork;
public tblHearingSchedulerService(ItblHearingSchedulerRepository objtblHearingSchedulerRepository, IUnitofWork unitOfWork)
{
 _tblHearingSchedulerRepository = objtblHearingSchedulerRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHearingSchedulerService Members
public IEnumerable<tblHearingScheduler> GettblHearingSchedulers()
{
 return _tblHearingSchedulerRepository.GetAll();
}
public IQueryable<tblHearingScheduler> GettblHearingSchedulers(Expression<Func<tblHearingScheduler, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHearingSchedulerRepository.GetMany(where);
}
public tblHearingScheduler GettblHearingSchedulerById(int id)
{
 return _tblHearingSchedulerRepository.GetById(id);
}
public void InserttblHearingScheduler(tblHearingScheduler objtblHearingScheduler)
{
_tblHearingSchedulerRepository.Add(objtblHearingScheduler);
_unitOfWork.Commit();
}
public void InsertBulktblHearingScheduler(IEnumerable<tblHearingScheduler> objtblHearingScheduler)
{
foreach (var item in objtblHearingScheduler)
{
 _tblHearingSchedulerRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHearingScheduler(tblHearingScheduler objtblHearingScheduler)
{
   _tblHearingSchedulerRepository.Update(objtblHearingScheduler);
   _unitOfWork.Commit();
 }
public void DeletetblHearingScheduler(tblHearingScheduler objtblHearingScheduler)
{
    _tblHearingSchedulerRepository.Delete(objtblHearingScheduler);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHearingSchedulerRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHearingSchedulerRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHearingSchedulerRepository != null)
       {
           _tblHearingSchedulerRepository.Dispose();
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
 ~tblHearingSchedulerService()
 {
     Dispose();
 }
}
}
