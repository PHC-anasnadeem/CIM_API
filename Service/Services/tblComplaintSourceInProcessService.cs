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
public class tblComplaintSourceInProcessService : ItblComplaintSourceInProcessService
{
private readonly ItblComplaintSourceInProcessRepository _tblComplaintSourceInProcessRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintSourceInProcessService(ItblComplaintSourceInProcessRepository objtblComplaintSourceInProcessRepository, IUnitofWork unitOfWork)
{
 _tblComplaintSourceInProcessRepository = objtblComplaintSourceInProcessRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintSourceInProcessService Members
public IEnumerable<tblComplaintSourceInProcess> GettblComplaintSourceInProcesss()
{
 return _tblComplaintSourceInProcessRepository.GetAll();
}
public IQueryable<tblComplaintSourceInProcess> GettblComplaintSourceInProcesss(Expression<Func<tblComplaintSourceInProcess, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintSourceInProcessRepository.GetMany(where);
}
public tblComplaintSourceInProcess GettblComplaintSourceInProcessById(int id)
{
 return _tblComplaintSourceInProcessRepository.GetById(id);
}
public void InserttblComplaintSourceInProcess(tblComplaintSourceInProcess objtblComplaintSourceInProcess)
{
_tblComplaintSourceInProcessRepository.Add(objtblComplaintSourceInProcess);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintSourceInProcess(IEnumerable<tblComplaintSourceInProcess> objtblComplaintSourceInProcess)
{
foreach (var item in objtblComplaintSourceInProcess)
{
 _tblComplaintSourceInProcessRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintSourceInProcess(tblComplaintSourceInProcess objtblComplaintSourceInProcess)
{
   _tblComplaintSourceInProcessRepository.Update(objtblComplaintSourceInProcess);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintSourceInProcess(tblComplaintSourceInProcess objtblComplaintSourceInProcess)
{
    _tblComplaintSourceInProcessRepository.Delete(objtblComplaintSourceInProcess);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintSourceInProcessRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintSourceInProcessRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintSourceInProcessRepository != null)
       {
           _tblComplaintSourceInProcessRepository.Dispose();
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
 ~tblComplaintSourceInProcessService()
 {
     Dispose();
 }
}
}
