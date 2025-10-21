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
public class tblFiles_From_JobService : ItblFiles_From_JobService
{
private readonly ItblFiles_From_JobRepository _tblFiles_From_JobRepository;
private readonly IUnitofWork _unitOfWork;
public tblFiles_From_JobService(ItblFiles_From_JobRepository objtblFiles_From_JobRepository, IUnitofWork unitOfWork)
{
 _tblFiles_From_JobRepository = objtblFiles_From_JobRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFiles_From_JobService Members
public IEnumerable<tblFiles_From_Job> GettblFiles_From_Jobs()
{
 return _tblFiles_From_JobRepository.GetAll();
}
public IQueryable<tblFiles_From_Job> GettblFiles_From_Jobs(Expression<Func<tblFiles_From_Job, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFiles_From_JobRepository.GetMany(where);
}
public tblFiles_From_Job GettblFiles_From_JobById(int id)
{
 return _tblFiles_From_JobRepository.GetById(id);
}
public void InserttblFiles_From_Job(tblFiles_From_Job objtblFiles_From_Job)
{
_tblFiles_From_JobRepository.Add(objtblFiles_From_Job);
_unitOfWork.Commit();
}
public void InsertBulktblFiles_From_Job(IEnumerable<tblFiles_From_Job> objtblFiles_From_Job)
{
foreach (var item in objtblFiles_From_Job)
{
 _tblFiles_From_JobRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFiles_From_Job(tblFiles_From_Job objtblFiles_From_Job)
{
   _tblFiles_From_JobRepository.Update(objtblFiles_From_Job);
   _unitOfWork.Commit();
 }
public void DeletetblFiles_From_Job(tblFiles_From_Job objtblFiles_From_Job)
{
    _tblFiles_From_JobRepository.Delete(objtblFiles_From_Job);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFiles_From_JobRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFiles_From_JobRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFiles_From_JobRepository != null)
       {
           _tblFiles_From_JobRepository.Dispose();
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
 ~tblFiles_From_JobService()
 {
     Dispose();
 }
}
}
