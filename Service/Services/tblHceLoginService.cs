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
public class tblHceLoginService : ItblHceLoginService
{
private readonly ItblHceLoginRepository _tblHceLoginRepository;
private readonly IUnitofWork _unitOfWork;
public tblHceLoginService(ItblHceLoginRepository objtblHceLoginRepository, IUnitofWork unitOfWork)
{
 _tblHceLoginRepository = objtblHceLoginRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHceLoginService Members
public IEnumerable<tblHceLogin> GettblHceLogins()
{
 return _tblHceLoginRepository.GetAll();
}
public IQueryable<tblHceLogin> GettblHceLogins(Expression<Func<tblHceLogin, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHceLoginRepository.GetMany(where);
}
public tblHceLogin GettblHceLoginById(int id)
{
 return _tblHceLoginRepository.GetById(id);
}
public void InserttblHceLogin(tblHceLogin objtblHceLogin)
{
_tblHceLoginRepository.Add(objtblHceLogin);
_unitOfWork.Commit();
}
public void InsertBulktblHceLogin(IEnumerable<tblHceLogin> objtblHceLogin)
{
foreach (var item in objtblHceLogin)
{
 _tblHceLoginRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHceLogin(tblHceLogin objtblHceLogin)
{
   _tblHceLoginRepository.Update(objtblHceLogin);
   _unitOfWork.Commit();
 }
public void DeletetblHceLogin(tblHceLogin objtblHceLogin)
{
    _tblHceLoginRepository.Delete(objtblHceLogin);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHceLoginRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHceLoginRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHceLoginRepository != null)
       {
           _tblHceLoginRepository.Dispose();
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
 ~tblHceLoginService()
 {
     Dispose();
 }
}
}
