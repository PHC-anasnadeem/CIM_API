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
public class tblJobs_NewService : ItblJobs_NewService
{
private readonly ItblJobs_NewRepository _tblJobs_NewRepository;
private readonly IUnitofWork _unitOfWork;
public tblJobs_NewService(ItblJobs_NewRepository objtblJobs_NewRepository, IUnitofWork unitOfWork)
{
 _tblJobs_NewRepository = objtblJobs_NewRepository;
 _unitOfWork = unitOfWork;
}
#region ItblJobs_NewService Members
public IEnumerable<tblJobs_New> GettblJobs_News()
{
 return _tblJobs_NewRepository.GetAll();
}
public IQueryable<tblJobs_New> GettblJobs_News(Expression<Func<tblJobs_New, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblJobs_NewRepository.GetMany(where);
}
public tblJobs_New GettblJobs_NewById(int id)
{
 return _tblJobs_NewRepository.GetById(id);
}
public void InserttblJobs_New(tblJobs_New objtblJobs_New)
{
_tblJobs_NewRepository.Add(objtblJobs_New);
_unitOfWork.Commit();
}
public void InsertBulktblJobs_New(IEnumerable<tblJobs_New> objtblJobs_New)
{
foreach (var item in objtblJobs_New)
{
 _tblJobs_NewRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblJobs_New(tblJobs_New objtblJobs_New)
{
   _tblJobs_NewRepository.Update(objtblJobs_New);
   _unitOfWork.Commit();
 }
public void DeletetblJobs_New(tblJobs_New objtblJobs_New)
{
    _tblJobs_NewRepository.Delete(objtblJobs_New);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblJobs_NewRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblJobs_NewRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblJobs_NewRepository != null)
       {
           _tblJobs_NewRepository.Dispose();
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
 ~tblJobs_NewService()
 {
     Dispose();
 }
}
}
