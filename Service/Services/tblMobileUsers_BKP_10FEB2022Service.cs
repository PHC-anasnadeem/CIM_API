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
public class tblMobileUsers_BKP_10FEB2022Service : ItblMobileUsers_BKP_10FEB2022Service
{
private readonly ItblMobileUsers_BKP_10FEB2022Repository _tblMobileUsers_BKP_10FEB2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUsers_BKP_10FEB2022Service(ItblMobileUsers_BKP_10FEB2022Repository objtblMobileUsers_BKP_10FEB2022Repository, IUnitofWork unitOfWork)
{
 _tblMobileUsers_BKP_10FEB2022Repository = objtblMobileUsers_BKP_10FEB2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUsers_BKP_10FEB2022Service Members
public IEnumerable<tblMobileUsers_BKP_10FEB2022> GettblMobileUsers_BKP_10FEB2022s()
{
 return _tblMobileUsers_BKP_10FEB2022Repository.GetAll();
}
public IQueryable<tblMobileUsers_BKP_10FEB2022> GettblMobileUsers_BKP_10FEB2022s(Expression<Func<tblMobileUsers_BKP_10FEB2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUsers_BKP_10FEB2022Repository.GetMany(where);
}
public tblMobileUsers_BKP_10FEB2022 GettblMobileUsers_BKP_10FEB2022ById(int id)
{
 return _tblMobileUsers_BKP_10FEB2022Repository.GetById(id);
}
public void InserttblMobileUsers_BKP_10FEB2022(tblMobileUsers_BKP_10FEB2022 objtblMobileUsers_BKP_10FEB2022)
{
_tblMobileUsers_BKP_10FEB2022Repository.Add(objtblMobileUsers_BKP_10FEB2022);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUsers_BKP_10FEB2022(IEnumerable<tblMobileUsers_BKP_10FEB2022> objtblMobileUsers_BKP_10FEB2022)
{
foreach (var item in objtblMobileUsers_BKP_10FEB2022)
{
 _tblMobileUsers_BKP_10FEB2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUsers_BKP_10FEB2022(tblMobileUsers_BKP_10FEB2022 objtblMobileUsers_BKP_10FEB2022)
{
   _tblMobileUsers_BKP_10FEB2022Repository.Update(objtblMobileUsers_BKP_10FEB2022);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUsers_BKP_10FEB2022(tblMobileUsers_BKP_10FEB2022 objtblMobileUsers_BKP_10FEB2022)
{
    _tblMobileUsers_BKP_10FEB2022Repository.Delete(objtblMobileUsers_BKP_10FEB2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUsers_BKP_10FEB2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUsers_BKP_10FEB2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUsers_BKP_10FEB2022Repository != null)
       {
           _tblMobileUsers_BKP_10FEB2022Repository.Dispose();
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
 ~tblMobileUsers_BKP_10FEB2022Service()
 {
     Dispose();
 }
}
}
