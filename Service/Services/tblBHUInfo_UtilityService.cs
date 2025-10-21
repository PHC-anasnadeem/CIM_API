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
public class tblBHUInfo_UtilityService : ItblBHUInfo_UtilityService
{
private readonly ItblBHUInfo_UtilityRepository _tblBHUInfo_UtilityRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUInfo_UtilityService(ItblBHUInfo_UtilityRepository objtblBHUInfo_UtilityRepository, IUnitofWork unitOfWork)
{
 _tblBHUInfo_UtilityRepository = objtblBHUInfo_UtilityRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUInfo_UtilityService Members
public IEnumerable<tblBHUInfo_Utility> GettblBHUInfo_Utilitys()
{
 return _tblBHUInfo_UtilityRepository.GetAll();
}
public IQueryable<tblBHUInfo_Utility> GettblBHUInfo_Utilitys(Expression<Func<tblBHUInfo_Utility, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUInfo_UtilityRepository.GetMany(where);
}
public tblBHUInfo_Utility GettblBHUInfo_UtilityById(int id)
{
 return _tblBHUInfo_UtilityRepository.GetById(id);
}
public void InserttblBHUInfo_Utility(tblBHUInfo_Utility objtblBHUInfo_Utility)
{
_tblBHUInfo_UtilityRepository.Add(objtblBHUInfo_Utility);
_unitOfWork.Commit();
}
public void InsertBulktblBHUInfo_Utility(IEnumerable<tblBHUInfo_Utility> objtblBHUInfo_Utility)
{
foreach (var item in objtblBHUInfo_Utility)
{
 _tblBHUInfo_UtilityRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUInfo_Utility(tblBHUInfo_Utility objtblBHUInfo_Utility)
{
   _tblBHUInfo_UtilityRepository.Update(objtblBHUInfo_Utility);
   _unitOfWork.Commit();
 }
public void DeletetblBHUInfo_Utility(tblBHUInfo_Utility objtblBHUInfo_Utility)
{
    _tblBHUInfo_UtilityRepository.Delete(objtblBHUInfo_Utility);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUInfo_UtilityRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUInfo_UtilityRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUInfo_UtilityRepository != null)
       {
           _tblBHUInfo_UtilityRepository.Dispose();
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
 ~tblBHUInfo_UtilityService()
 {
     Dispose();
 }
}
}
