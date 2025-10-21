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
public class tblMobileUsers_BKP_29May2024Service : ItblMobileUsers_BKP_29May2024Service
{
private readonly ItblMobileUsers_BKP_29May2024Repository _tblMobileUsers_BKP_29May2024Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUsers_BKP_29May2024Service(ItblMobileUsers_BKP_29May2024Repository objtblMobileUsers_BKP_29May2024Repository, IUnitofWork unitOfWork)
{
 _tblMobileUsers_BKP_29May2024Repository = objtblMobileUsers_BKP_29May2024Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUsers_BKP_29May2024Service Members
public IEnumerable<tblMobileUsers_BKP_29May2024> GettblMobileUsers_BKP_29May2024s()
{
 return _tblMobileUsers_BKP_29May2024Repository.GetAll();
}
public IQueryable<tblMobileUsers_BKP_29May2024> GettblMobileUsers_BKP_29May2024s(Expression<Func<tblMobileUsers_BKP_29May2024, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUsers_BKP_29May2024Repository.GetMany(where);
}
public tblMobileUsers_BKP_29May2024 GettblMobileUsers_BKP_29May2024ById(int id)
{
 return _tblMobileUsers_BKP_29May2024Repository.GetById(id);
}
public void InserttblMobileUsers_BKP_29May2024(tblMobileUsers_BKP_29May2024 objtblMobileUsers_BKP_29May2024)
{
_tblMobileUsers_BKP_29May2024Repository.Add(objtblMobileUsers_BKP_29May2024);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUsers_BKP_29May2024(IEnumerable<tblMobileUsers_BKP_29May2024> objtblMobileUsers_BKP_29May2024)
{
foreach (var item in objtblMobileUsers_BKP_29May2024)
{
 _tblMobileUsers_BKP_29May2024Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUsers_BKP_29May2024(tblMobileUsers_BKP_29May2024 objtblMobileUsers_BKP_29May2024)
{
   _tblMobileUsers_BKP_29May2024Repository.Update(objtblMobileUsers_BKP_29May2024);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUsers_BKP_29May2024(tblMobileUsers_BKP_29May2024 objtblMobileUsers_BKP_29May2024)
{
    _tblMobileUsers_BKP_29May2024Repository.Delete(objtblMobileUsers_BKP_29May2024);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUsers_BKP_29May2024Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUsers_BKP_29May2024Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUsers_BKP_29May2024Repository != null)
       {
           _tblMobileUsers_BKP_29May2024Repository.Dispose();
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
 ~tblMobileUsers_BKP_29May2024Service()
 {
     Dispose();
 }
}
}
