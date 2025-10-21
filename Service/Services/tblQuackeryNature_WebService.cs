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
public class tblQuackeryNature_WebService : ItblQuackeryNature_WebService
{
private readonly ItblQuackeryNature_WebRepository _tblQuackeryNature_WebRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackeryNature_WebService(ItblQuackeryNature_WebRepository objtblQuackeryNature_WebRepository, IUnitofWork unitOfWork)
{
 _tblQuackeryNature_WebRepository = objtblQuackeryNature_WebRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackeryNature_WebService Members
public IEnumerable<tblQuackeryNature_Web> GettblQuackeryNature_Webs()
{
 return _tblQuackeryNature_WebRepository.GetAll();
}
public IQueryable<tblQuackeryNature_Web> GettblQuackeryNature_Webs(Expression<Func<tblQuackeryNature_Web, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackeryNature_WebRepository.GetMany(where);
}
public tblQuackeryNature_Web GettblQuackeryNature_WebById(int id)
{
 return _tblQuackeryNature_WebRepository.GetById(id);
}
public void InserttblQuackeryNature_Web(tblQuackeryNature_Web objtblQuackeryNature_Web)
{
_tblQuackeryNature_WebRepository.Add(objtblQuackeryNature_Web);
_unitOfWork.Commit();
}
public void InsertBulktblQuackeryNature_Web(IEnumerable<tblQuackeryNature_Web> objtblQuackeryNature_Web)
{
foreach (var item in objtblQuackeryNature_Web)
{
 _tblQuackeryNature_WebRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackeryNature_Web(tblQuackeryNature_Web objtblQuackeryNature_Web)
{
   _tblQuackeryNature_WebRepository.Update(objtblQuackeryNature_Web);
   _unitOfWork.Commit();
 }
public void DeletetblQuackeryNature_Web(tblQuackeryNature_Web objtblQuackeryNature_Web)
{
    _tblQuackeryNature_WebRepository.Delete(objtblQuackeryNature_Web);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackeryNature_WebRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackeryNature_WebRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackeryNature_WebRepository != null)
       {
           _tblQuackeryNature_WebRepository.Dispose();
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
 ~tblQuackeryNature_WebService()
 {
     Dispose();
 }
}
}
