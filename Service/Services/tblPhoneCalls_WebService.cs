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
public class tblPhoneCalls_WebService : ItblPhoneCalls_WebService
{
private readonly ItblPhoneCalls_WebRepository _tblPhoneCalls_WebRepository;
private readonly IUnitofWork _unitOfWork;
public tblPhoneCalls_WebService(ItblPhoneCalls_WebRepository objtblPhoneCalls_WebRepository, IUnitofWork unitOfWork)
{
 _tblPhoneCalls_WebRepository = objtblPhoneCalls_WebRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPhoneCalls_WebService Members
public IEnumerable<tblPhoneCalls_Web> GettblPhoneCalls_Webs()
{
 return _tblPhoneCalls_WebRepository.GetAll();
}
public IQueryable<tblPhoneCalls_Web> GettblPhoneCalls_Webs(Expression<Func<tblPhoneCalls_Web, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPhoneCalls_WebRepository.GetMany(where);
}
public tblPhoneCalls_Web GettblPhoneCalls_WebById(int id)
{
 return _tblPhoneCalls_WebRepository.GetById(id);
}
public void InserttblPhoneCalls_Web(tblPhoneCalls_Web objtblPhoneCalls_Web)
{
_tblPhoneCalls_WebRepository.Add(objtblPhoneCalls_Web);
_unitOfWork.Commit();
}
public void InsertBulktblPhoneCalls_Web(IEnumerable<tblPhoneCalls_Web> objtblPhoneCalls_Web)
{
foreach (var item in objtblPhoneCalls_Web)
{
 _tblPhoneCalls_WebRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPhoneCalls_Web(tblPhoneCalls_Web objtblPhoneCalls_Web)
{
   _tblPhoneCalls_WebRepository.Update(objtblPhoneCalls_Web);
   _unitOfWork.Commit();
 }
public void DeletetblPhoneCalls_Web(tblPhoneCalls_Web objtblPhoneCalls_Web)
{
    _tblPhoneCalls_WebRepository.Delete(objtblPhoneCalls_Web);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPhoneCalls_WebRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPhoneCalls_WebRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPhoneCalls_WebRepository != null)
       {
           _tblPhoneCalls_WebRepository.Dispose();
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
 ~tblPhoneCalls_WebService()
 {
     Dispose();
 }
}
}
