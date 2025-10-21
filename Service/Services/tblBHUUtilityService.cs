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
public class tblBHUUtilityService : ItblBHUUtilityService
{
private readonly ItblBHUUtilityRepository _tblBHUUtilityRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUUtilityService(ItblBHUUtilityRepository objtblBHUUtilityRepository, IUnitofWork unitOfWork)
{
 _tblBHUUtilityRepository = objtblBHUUtilityRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUUtilityService Members
public IEnumerable<tblBHUUtility> GettblBHUUtilitys()
{
 return _tblBHUUtilityRepository.GetAll();
}
public IQueryable<tblBHUUtility> GettblBHUUtilitys(Expression<Func<tblBHUUtility, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUUtilityRepository.GetMany(where);
}
public tblBHUUtility GettblBHUUtilityById(int id)
{
 return _tblBHUUtilityRepository.GetById(id);
}
public void InserttblBHUUtility(tblBHUUtility objtblBHUUtility)
{
_tblBHUUtilityRepository.Add(objtblBHUUtility);
_unitOfWork.Commit();
}
public void InsertBulktblBHUUtility(IEnumerable<tblBHUUtility> objtblBHUUtility)
{
foreach (var item in objtblBHUUtility)
{
 _tblBHUUtilityRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUUtility(tblBHUUtility objtblBHUUtility)
{
   _tblBHUUtilityRepository.Update(objtblBHUUtility);
   _unitOfWork.Commit();
 }
public void DeletetblBHUUtility(tblBHUUtility objtblBHUUtility)
{
    _tblBHUUtilityRepository.Delete(objtblBHUUtility);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUUtilityRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUUtilityRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUUtilityRepository != null)
       {
           _tblBHUUtilityRepository.Dispose();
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
 ~tblBHUUtilityService()
 {
     Dispose();
 }
}
}
