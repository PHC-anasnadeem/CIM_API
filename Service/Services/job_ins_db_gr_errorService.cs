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
public class job_ins_db_gr_errorService : Ijob_ins_db_gr_errorService
{
private readonly Ijob_ins_db_gr_errorRepository _job_ins_db_gr_errorRepository;
private readonly IUnitofWork _unitOfWork;
public job_ins_db_gr_errorService(Ijob_ins_db_gr_errorRepository objjob_ins_db_gr_errorRepository, IUnitofWork unitOfWork)
{
 _job_ins_db_gr_errorRepository = objjob_ins_db_gr_errorRepository;
 _unitOfWork = unitOfWork;
}
#region Ijob_ins_db_gr_errorService Members
public IEnumerable<job_ins_db_gr_error> Getjob_ins_db_gr_errors()
{
 return _job_ins_db_gr_errorRepository.GetAll();
}
public IQueryable<job_ins_db_gr_error> Getjob_ins_db_gr_errors(Expression<Func<job_ins_db_gr_error, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _job_ins_db_gr_errorRepository.GetMany(where);
}
public job_ins_db_gr_error Getjob_ins_db_gr_errorById(int id)
{
 return _job_ins_db_gr_errorRepository.GetById(id);
}
public void Insertjob_ins_db_gr_error(job_ins_db_gr_error objjob_ins_db_gr_error)
{
_job_ins_db_gr_errorRepository.Add(objjob_ins_db_gr_error);
_unitOfWork.Commit();
}
public void InsertBulkjob_ins_db_gr_error(IEnumerable<job_ins_db_gr_error> objjob_ins_db_gr_error)
{
foreach (var item in objjob_ins_db_gr_error)
{
 _job_ins_db_gr_errorRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatejob_ins_db_gr_error(job_ins_db_gr_error objjob_ins_db_gr_error)
{
   _job_ins_db_gr_errorRepository.Update(objjob_ins_db_gr_error);
   _unitOfWork.Commit();
 }
public void Deletejob_ins_db_gr_error(job_ins_db_gr_error objjob_ins_db_gr_error)
{
    _job_ins_db_gr_errorRepository.Delete(objjob_ins_db_gr_error);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _job_ins_db_gr_errorRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _job_ins_db_gr_errorRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_job_ins_db_gr_errorRepository != null)
       {
           _job_ins_db_gr_errorRepository.Dispose();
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
 ~job_ins_db_gr_errorService()
 {
     Dispose();
 }
}
}
