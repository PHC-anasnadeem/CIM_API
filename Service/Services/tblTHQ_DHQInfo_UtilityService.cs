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
public class tblTHQ_DHQInfo_UtilityService : ItblTHQ_DHQInfo_UtilityService
{
private readonly ItblTHQ_DHQInfo_UtilityRepository _tblTHQ_DHQInfo_UtilityRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQInfo_UtilityService(ItblTHQ_DHQInfo_UtilityRepository objtblTHQ_DHQInfo_UtilityRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQInfo_UtilityRepository = objtblTHQ_DHQInfo_UtilityRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQInfo_UtilityService Members
public IEnumerable<tblTHQ_DHQInfo_Utility> GettblTHQ_DHQInfo_Utilitys()
{
 return _tblTHQ_DHQInfo_UtilityRepository.GetAll();
}
public IQueryable<tblTHQ_DHQInfo_Utility> GettblTHQ_DHQInfo_Utilitys(Expression<Func<tblTHQ_DHQInfo_Utility, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQInfo_UtilityRepository.GetMany(where);
}
public tblTHQ_DHQInfo_Utility GettblTHQ_DHQInfo_UtilityById(int id)
{
 return _tblTHQ_DHQInfo_UtilityRepository.GetById(id);
}
public void InserttblTHQ_DHQInfo_Utility(tblTHQ_DHQInfo_Utility objtblTHQ_DHQInfo_Utility)
{
_tblTHQ_DHQInfo_UtilityRepository.Add(objtblTHQ_DHQInfo_Utility);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQInfo_Utility(IEnumerable<tblTHQ_DHQInfo_Utility> objtblTHQ_DHQInfo_Utility)
{
foreach (var item in objtblTHQ_DHQInfo_Utility)
{
 _tblTHQ_DHQInfo_UtilityRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQInfo_Utility(tblTHQ_DHQInfo_Utility objtblTHQ_DHQInfo_Utility)
{
   _tblTHQ_DHQInfo_UtilityRepository.Update(objtblTHQ_DHQInfo_Utility);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQInfo_Utility(tblTHQ_DHQInfo_Utility objtblTHQ_DHQInfo_Utility)
{
    _tblTHQ_DHQInfo_UtilityRepository.Delete(objtblTHQ_DHQInfo_Utility);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQInfo_UtilityRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQInfo_UtilityRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQInfo_UtilityRepository != null)
       {
           _tblTHQ_DHQInfo_UtilityRepository.Dispose();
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
 ~tblTHQ_DHQInfo_UtilityService()
 {
     Dispose();
 }
}
}
