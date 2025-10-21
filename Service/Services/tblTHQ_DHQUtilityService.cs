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
public class tblTHQ_DHQUtilityService : ItblTHQ_DHQUtilityService
{
private readonly ItblTHQ_DHQUtilityRepository _tblTHQ_DHQUtilityRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQUtilityService(ItblTHQ_DHQUtilityRepository objtblTHQ_DHQUtilityRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQUtilityRepository = objtblTHQ_DHQUtilityRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQUtilityService Members
public IEnumerable<tblTHQ_DHQUtility> GettblTHQ_DHQUtilitys()
{
 return _tblTHQ_DHQUtilityRepository.GetAll();
}
public IQueryable<tblTHQ_DHQUtility> GettblTHQ_DHQUtilitys(Expression<Func<tblTHQ_DHQUtility, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQUtilityRepository.GetMany(where);
}
public tblTHQ_DHQUtility GettblTHQ_DHQUtilityById(int id)
{
 return _tblTHQ_DHQUtilityRepository.GetById(id);
}
public void InserttblTHQ_DHQUtility(tblTHQ_DHQUtility objtblTHQ_DHQUtility)
{
_tblTHQ_DHQUtilityRepository.Add(objtblTHQ_DHQUtility);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQUtility(IEnumerable<tblTHQ_DHQUtility> objtblTHQ_DHQUtility)
{
foreach (var item in objtblTHQ_DHQUtility)
{
 _tblTHQ_DHQUtilityRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQUtility(tblTHQ_DHQUtility objtblTHQ_DHQUtility)
{
   _tblTHQ_DHQUtilityRepository.Update(objtblTHQ_DHQUtility);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQUtility(tblTHQ_DHQUtility objtblTHQ_DHQUtility)
{
    _tblTHQ_DHQUtilityRepository.Delete(objtblTHQ_DHQUtility);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQUtilityRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQUtilityRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQUtilityRepository != null)
       {
           _tblTHQ_DHQUtilityRepository.Dispose();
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
 ~tblTHQ_DHQUtilityService()
 {
     Dispose();
 }
}
}
