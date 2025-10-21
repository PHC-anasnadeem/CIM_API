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
public class tblJobService : ItblJobService
{
private readonly ItblJobRepository _tblJobRepository;
private readonly IUnitofWork _unitOfWork;
public tblJobService(ItblJobRepository objtblJobRepository, IUnitofWork unitOfWork)
{
 _tblJobRepository = objtblJobRepository;
 _unitOfWork = unitOfWork;
}
#region ItblJobService Members
public IEnumerable<tblJob> GettblJobs()
{
 return _tblJobRepository.GetAll();
}
public IQueryable<tblJob> GettblJobs(Expression<Func<tblJob, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblJobRepository.GetMany(where);
}
public tblJob GettblJobById(int id)
{
 return _tblJobRepository.GetById(id);
}
public void InserttblJob(tblJob objtblJob)
{
_tblJobRepository.Add(objtblJob);
_unitOfWork.Commit();
}
public void InsertBulktblJob(IEnumerable<tblJob> objtblJob)
{
foreach (var item in objtblJob)
{
 _tblJobRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblJob(tblJob objtblJob)
{
   _tblJobRepository.Update(objtblJob);
   _unitOfWork.Commit();
 }
public void DeletetblJob(tblJob objtblJob)
{
    _tblJobRepository.Delete(objtblJob);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblJobRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblJobRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblJobRepository != null)
       {
           _tblJobRepository.Dispose();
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
 ~tblJobService()
 {
     Dispose();
 }
}
}
