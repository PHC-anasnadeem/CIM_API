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
public class tblMobileUsers_BKP_17JAN2023Service : ItblMobileUsers_BKP_17JAN2023Service
{
private readonly ItblMobileUsers_BKP_17JAN2023Repository _tblMobileUsers_BKP_17JAN2023Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUsers_BKP_17JAN2023Service(ItblMobileUsers_BKP_17JAN2023Repository objtblMobileUsers_BKP_17JAN2023Repository, IUnitofWork unitOfWork)
{
 _tblMobileUsers_BKP_17JAN2023Repository = objtblMobileUsers_BKP_17JAN2023Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUsers_BKP_17JAN2023Service Members
public IEnumerable<tblMobileUsers_BKP_17JAN2023> GettblMobileUsers_BKP_17JAN2023s()
{
 return _tblMobileUsers_BKP_17JAN2023Repository.GetAll();
}
public IQueryable<tblMobileUsers_BKP_17JAN2023> GettblMobileUsers_BKP_17JAN2023s(Expression<Func<tblMobileUsers_BKP_17JAN2023, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUsers_BKP_17JAN2023Repository.GetMany(where);
}
public tblMobileUsers_BKP_17JAN2023 GettblMobileUsers_BKP_17JAN2023ById(int id)
{
 return _tblMobileUsers_BKP_17JAN2023Repository.GetById(id);
}
public void InserttblMobileUsers_BKP_17JAN2023(tblMobileUsers_BKP_17JAN2023 objtblMobileUsers_BKP_17JAN2023)
{
_tblMobileUsers_BKP_17JAN2023Repository.Add(objtblMobileUsers_BKP_17JAN2023);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUsers_BKP_17JAN2023(IEnumerable<tblMobileUsers_BKP_17JAN2023> objtblMobileUsers_BKP_17JAN2023)
{
foreach (var item in objtblMobileUsers_BKP_17JAN2023)
{
 _tblMobileUsers_BKP_17JAN2023Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUsers_BKP_17JAN2023(tblMobileUsers_BKP_17JAN2023 objtblMobileUsers_BKP_17JAN2023)
{
   _tblMobileUsers_BKP_17JAN2023Repository.Update(objtblMobileUsers_BKP_17JAN2023);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUsers_BKP_17JAN2023(tblMobileUsers_BKP_17JAN2023 objtblMobileUsers_BKP_17JAN2023)
{
    _tblMobileUsers_BKP_17JAN2023Repository.Delete(objtblMobileUsers_BKP_17JAN2023);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUsers_BKP_17JAN2023Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUsers_BKP_17JAN2023Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUsers_BKP_17JAN2023Repository != null)
       {
           _tblMobileUsers_BKP_17JAN2023Repository.Dispose();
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
 ~tblMobileUsers_BKP_17JAN2023Service()
 {
     Dispose();
 }
}
}
