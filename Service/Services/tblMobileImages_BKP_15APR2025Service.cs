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
public class tblMobileImages_BKP_15APR2025Service : ItblMobileImages_BKP_15APR2025Service
{
private readonly ItblMobileImages_BKP_15APR2025Repository _tblMobileImages_BKP_15APR2025Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileImages_BKP_15APR2025Service(ItblMobileImages_BKP_15APR2025Repository objtblMobileImages_BKP_15APR2025Repository, IUnitofWork unitOfWork)
{
 _tblMobileImages_BKP_15APR2025Repository = objtblMobileImages_BKP_15APR2025Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileImages_BKP_15APR2025Service Members
public IEnumerable<tblMobileImages_BKP_15APR2025> GettblMobileImages_BKP_15APR2025s()
{
 return _tblMobileImages_BKP_15APR2025Repository.GetAll();
}
public IQueryable<tblMobileImages_BKP_15APR2025> GettblMobileImages_BKP_15APR2025s(Expression<Func<tblMobileImages_BKP_15APR2025, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileImages_BKP_15APR2025Repository.GetMany(where);
}
public tblMobileImages_BKP_15APR2025 GettblMobileImages_BKP_15APR2025ById(int id)
{
 return _tblMobileImages_BKP_15APR2025Repository.GetById(id);
}
public void InserttblMobileImages_BKP_15APR2025(tblMobileImages_BKP_15APR2025 objtblMobileImages_BKP_15APR2025)
{
_tblMobileImages_BKP_15APR2025Repository.Add(objtblMobileImages_BKP_15APR2025);
_unitOfWork.Commit();
}
public void InsertBulktblMobileImages_BKP_15APR2025(IEnumerable<tblMobileImages_BKP_15APR2025> objtblMobileImages_BKP_15APR2025)
{
foreach (var item in objtblMobileImages_BKP_15APR2025)
{
 _tblMobileImages_BKP_15APR2025Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileImages_BKP_15APR2025(tblMobileImages_BKP_15APR2025 objtblMobileImages_BKP_15APR2025)
{
   _tblMobileImages_BKP_15APR2025Repository.Update(objtblMobileImages_BKP_15APR2025);
   _unitOfWork.Commit();
 }
public void DeletetblMobileImages_BKP_15APR2025(tblMobileImages_BKP_15APR2025 objtblMobileImages_BKP_15APR2025)
{
    _tblMobileImages_BKP_15APR2025Repository.Delete(objtblMobileImages_BKP_15APR2025);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileImages_BKP_15APR2025Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileImages_BKP_15APR2025Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileImages_BKP_15APR2025Repository != null)
       {
           _tblMobileImages_BKP_15APR2025Repository.Dispose();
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
 ~tblMobileImages_BKP_15APR2025Service()
 {
     Dispose();
 }
}
}
