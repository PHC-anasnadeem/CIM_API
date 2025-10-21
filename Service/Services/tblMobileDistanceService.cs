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
public class tblMobileDistanceService : ItblMobileDistanceService
{
private readonly ItblMobileDistanceRepository _tblMobileDistanceRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileDistanceService(ItblMobileDistanceRepository objtblMobileDistanceRepository, IUnitofWork unitOfWork)
{
 _tblMobileDistanceRepository = objtblMobileDistanceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileDistanceService Members
public IEnumerable<tblMobileDistance> GettblMobileDistances()
{
 return _tblMobileDistanceRepository.GetAll();
}
public IQueryable<tblMobileDistance> GettblMobileDistances(Expression<Func<tblMobileDistance, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileDistanceRepository.GetMany(where);
}
public tblMobileDistance GettblMobileDistanceById(int id)
{
 return _tblMobileDistanceRepository.GetById(id);
}
public void InserttblMobileDistance(tblMobileDistance objtblMobileDistance)
{
_tblMobileDistanceRepository.Add(objtblMobileDistance);
_unitOfWork.Commit();
}
public void InsertBulktblMobileDistance(IEnumerable<tblMobileDistance> objtblMobileDistance)
{
foreach (var item in objtblMobileDistance)
{
 _tblMobileDistanceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileDistance(tblMobileDistance objtblMobileDistance)
{
   _tblMobileDistanceRepository.Update(objtblMobileDistance);
   _unitOfWork.Commit();
 }
public void DeletetblMobileDistance(tblMobileDistance objtblMobileDistance)
{
    _tblMobileDistanceRepository.Delete(objtblMobileDistance);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileDistanceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileDistanceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileDistanceRepository != null)
       {
           _tblMobileDistanceRepository.Dispose();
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
 ~tblMobileDistanceService()
 {
     Dispose();
 }
}
}
