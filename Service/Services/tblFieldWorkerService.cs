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
public class tblFieldWorkerService : ItblFieldWorkerService
{
private readonly ItblFieldWorkerRepository _tblFieldWorkerRepository;
private readonly IUnitofWork _unitOfWork;
public tblFieldWorkerService(ItblFieldWorkerRepository objtblFieldWorkerRepository, IUnitofWork unitOfWork)
{
 _tblFieldWorkerRepository = objtblFieldWorkerRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFieldWorkerService Members
public IEnumerable<tblFieldWorker> GettblFieldWorkers()
{
 return _tblFieldWorkerRepository.GetAll();
}
public IQueryable<tblFieldWorker> GettblFieldWorkers(Expression<Func<tblFieldWorker, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFieldWorkerRepository.GetMany(where);
}
public tblFieldWorker GettblFieldWorkerById(int id)
{
 return _tblFieldWorkerRepository.GetById(id);
}
public void InserttblFieldWorker(tblFieldWorker objtblFieldWorker)
{
_tblFieldWorkerRepository.Add(objtblFieldWorker);
_unitOfWork.Commit();
}
public void InsertBulktblFieldWorker(IEnumerable<tblFieldWorker> objtblFieldWorker)
{
foreach (var item in objtblFieldWorker)
{
 _tblFieldWorkerRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFieldWorker(tblFieldWorker objtblFieldWorker)
{
   _tblFieldWorkerRepository.Update(objtblFieldWorker);
   _unitOfWork.Commit();
 }
public void DeletetblFieldWorker(tblFieldWorker objtblFieldWorker)
{
    _tblFieldWorkerRepository.Delete(objtblFieldWorker);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFieldWorkerRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFieldWorkerRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFieldWorkerRepository != null)
       {
           _tblFieldWorkerRepository.Dispose();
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
 ~tblFieldWorkerService()
 {
     Dispose();
 }
}
}
