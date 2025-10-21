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
public class tblQuackSealed_WebService : ItblQuackSealed_WebService
{
private readonly ItblQuackSealed_WebRepository _tblQuackSealed_WebRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackSealed_WebService(ItblQuackSealed_WebRepository objtblQuackSealed_WebRepository, IUnitofWork unitOfWork)
{
 _tblQuackSealed_WebRepository = objtblQuackSealed_WebRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackSealed_WebService Members
public IEnumerable<tblQuackSealed_Web> GettblQuackSealed_Webs()
{
 return _tblQuackSealed_WebRepository.GetAll();
}
public IQueryable<tblQuackSealed_Web> GettblQuackSealed_Webs(Expression<Func<tblQuackSealed_Web, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackSealed_WebRepository.GetMany(where);
}
public tblQuackSealed_Web GettblQuackSealed_WebById(int id)
{
 return _tblQuackSealed_WebRepository.GetById(id);
}
public void InserttblQuackSealed_Web(tblQuackSealed_Web objtblQuackSealed_Web)
{
_tblQuackSealed_WebRepository.Add(objtblQuackSealed_Web);
_unitOfWork.Commit();
}
public void InsertBulktblQuackSealed_Web(IEnumerable<tblQuackSealed_Web> objtblQuackSealed_Web)
{
foreach (var item in objtblQuackSealed_Web)
{
 _tblQuackSealed_WebRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackSealed_Web(tblQuackSealed_Web objtblQuackSealed_Web)
{
   _tblQuackSealed_WebRepository.Update(objtblQuackSealed_Web);
   _unitOfWork.Commit();
 }
public void DeletetblQuackSealed_Web(tblQuackSealed_Web objtblQuackSealed_Web)
{
    _tblQuackSealed_WebRepository.Delete(objtblQuackSealed_Web);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackSealed_WebRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackSealed_WebRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackSealed_WebRepository != null)
       {
           _tblQuackSealed_WebRepository.Dispose();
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
 ~tblQuackSealed_WebService()
 {
     Dispose();
 }
}
}
