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
public class tblHCSP_FieldWorkerService : ItblHCSP_FieldWorkerService
{
private readonly ItblHCSP_FieldWorkerRepository _tblHCSP_FieldWorkerRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_FieldWorkerService(ItblHCSP_FieldWorkerRepository objtblHCSP_FieldWorkerRepository, IUnitofWork unitOfWork)
{
 _tblHCSP_FieldWorkerRepository = objtblHCSP_FieldWorkerRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_FieldWorkerService Members
public IEnumerable<tblHCSP_FieldWorker> GettblHCSP_FieldWorkers()
{
 return _tblHCSP_FieldWorkerRepository.GetAll();
}
public IQueryable<tblHCSP_FieldWorker> GettblHCSP_FieldWorkers(Expression<Func<tblHCSP_FieldWorker, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_FieldWorkerRepository.GetMany(where);
}
public tblHCSP_FieldWorker GettblHCSP_FieldWorkerById(int id)
{
 return _tblHCSP_FieldWorkerRepository.GetById(id);
}
public void InserttblHCSP_FieldWorker(tblHCSP_FieldWorker objtblHCSP_FieldWorker)
{
_tblHCSP_FieldWorkerRepository.Add(objtblHCSP_FieldWorker);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_FieldWorker(IEnumerable<tblHCSP_FieldWorker> objtblHCSP_FieldWorker)
{
foreach (var item in objtblHCSP_FieldWorker)
{
 _tblHCSP_FieldWorkerRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_FieldWorker(tblHCSP_FieldWorker objtblHCSP_FieldWorker)
{
   _tblHCSP_FieldWorkerRepository.Update(objtblHCSP_FieldWorker);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_FieldWorker(tblHCSP_FieldWorker objtblHCSP_FieldWorker)
{
    _tblHCSP_FieldWorkerRepository.Delete(objtblHCSP_FieldWorker);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_FieldWorkerRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_FieldWorkerRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_FieldWorkerRepository != null)
       {
           _tblHCSP_FieldWorkerRepository.Dispose();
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
 ~tblHCSP_FieldWorkerService()
 {
     Dispose();
 }
}
}
