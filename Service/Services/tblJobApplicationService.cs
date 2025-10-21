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
public class tblJobApplicationService : ItblJobApplicationService
{
private readonly ItblJobApplicationRepository _tblJobApplicationRepository;
private readonly IUnitofWork _unitOfWork;
public tblJobApplicationService(ItblJobApplicationRepository objtblJobApplicationRepository, IUnitofWork unitOfWork)
{
 _tblJobApplicationRepository = objtblJobApplicationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblJobApplicationService Members
public IEnumerable<tblJobApplication> GettblJobApplications()
{
 return _tblJobApplicationRepository.GetAll();
}
public IQueryable<tblJobApplication> GettblJobApplications(Expression<Func<tblJobApplication, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblJobApplicationRepository.GetMany(where);
}
public tblJobApplication GettblJobApplicationById(int id)
{
 return _tblJobApplicationRepository.GetById(id);
}
public void InserttblJobApplication(tblJobApplication objtblJobApplication)
{
_tblJobApplicationRepository.Add(objtblJobApplication);
_unitOfWork.Commit();
}
public void InsertBulktblJobApplication(IEnumerable<tblJobApplication> objtblJobApplication)
{
foreach (var item in objtblJobApplication)
{
 _tblJobApplicationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblJobApplication(tblJobApplication objtblJobApplication)
{
   _tblJobApplicationRepository.Update(objtblJobApplication);
   _unitOfWork.Commit();
 }
public void DeletetblJobApplication(tblJobApplication objtblJobApplication)
{
    _tblJobApplicationRepository.Delete(objtblJobApplication);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblJobApplicationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblJobApplicationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblJobApplicationRepository != null)
       {
           _tblJobApplicationRepository.Dispose();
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
 ~tblJobApplicationService()
 {
     Dispose();
 }
}
}
