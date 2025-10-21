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
public class tblMobileAppVerService : ItblMobileAppVerService
{
private readonly ItblMobileAppVerRepository _tblMobileAppVerRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileAppVerService(ItblMobileAppVerRepository objtblMobileAppVerRepository, IUnitofWork unitOfWork)
{
 _tblMobileAppVerRepository = objtblMobileAppVerRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileAppVerService Members
public IEnumerable<tblMobileAppVer> GettblMobileAppVers()
{
 return _tblMobileAppVerRepository.GetAll();
}
public IQueryable<tblMobileAppVer> GettblMobileAppVers(Expression<Func<tblMobileAppVer, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileAppVerRepository.GetMany(where);
}
public tblMobileAppVer GettblMobileAppVerById(int id)
{
 return _tblMobileAppVerRepository.GetById(id);
}
public void InserttblMobileAppVer(tblMobileAppVer objtblMobileAppVer)
{
_tblMobileAppVerRepository.Add(objtblMobileAppVer);
_unitOfWork.Commit();
}
public void InsertBulktblMobileAppVer(IEnumerable<tblMobileAppVer> objtblMobileAppVer)
{
foreach (var item in objtblMobileAppVer)
{
 _tblMobileAppVerRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileAppVer(tblMobileAppVer objtblMobileAppVer)
{
   _tblMobileAppVerRepository.Update(objtblMobileAppVer);
   _unitOfWork.Commit();
 }
public void DeletetblMobileAppVer(tblMobileAppVer objtblMobileAppVer)
{
    _tblMobileAppVerRepository.Delete(objtblMobileAppVer);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileAppVerRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileAppVerRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileAppVerRepository != null)
       {
           _tblMobileAppVerRepository.Dispose();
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
 ~tblMobileAppVerService()
 {
     Dispose();
 }
}
}
