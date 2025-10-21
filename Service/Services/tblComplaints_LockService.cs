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
public class tblComplaints_LockService : ItblComplaints_LockService
{
private readonly ItblComplaints_LockRepository _tblComplaints_LockRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaints_LockService(ItblComplaints_LockRepository objtblComplaints_LockRepository, IUnitofWork unitOfWork)
{
 _tblComplaints_LockRepository = objtblComplaints_LockRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaints_LockService Members
public IEnumerable<tblComplaints_Lock> GettblComplaints_Locks()
{
 return _tblComplaints_LockRepository.GetAll();
}
public IQueryable<tblComplaints_Lock> GettblComplaints_Locks(Expression<Func<tblComplaints_Lock, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaints_LockRepository.GetMany(where);
}
public tblComplaints_Lock GettblComplaints_LockById(int id)
{
 return _tblComplaints_LockRepository.GetById(id);
}
public void InserttblComplaints_Lock(tblComplaints_Lock objtblComplaints_Lock)
{
_tblComplaints_LockRepository.Add(objtblComplaints_Lock);
_unitOfWork.Commit();
}
public void InsertBulktblComplaints_Lock(IEnumerable<tblComplaints_Lock> objtblComplaints_Lock)
{
foreach (var item in objtblComplaints_Lock)
{
 _tblComplaints_LockRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaints_Lock(tblComplaints_Lock objtblComplaints_Lock)
{
   _tblComplaints_LockRepository.Update(objtblComplaints_Lock);
   _unitOfWork.Commit();
 }
public void DeletetblComplaints_Lock(tblComplaints_Lock objtblComplaints_Lock)
{
    _tblComplaints_LockRepository.Delete(objtblComplaints_Lock);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaints_LockRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaints_LockRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaints_LockRepository != null)
       {
           _tblComplaints_LockRepository.Dispose();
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
 ~tblComplaints_LockService()
 {
     Dispose();
 }
}
}
