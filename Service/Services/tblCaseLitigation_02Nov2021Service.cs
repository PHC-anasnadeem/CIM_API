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
public class tblCaseLitigation_02Nov2021Service : ItblCaseLitigation_02Nov2021Service
{
private readonly ItblCaseLitigation_02Nov2021Repository _tblCaseLitigation_02Nov2021Repository;
private readonly IUnitofWork _unitOfWork;
public tblCaseLitigation_02Nov2021Service(ItblCaseLitigation_02Nov2021Repository objtblCaseLitigation_02Nov2021Repository, IUnitofWork unitOfWork)
{
 _tblCaseLitigation_02Nov2021Repository = objtblCaseLitigation_02Nov2021Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseLitigation_02Nov2021Service Members
public IEnumerable<tblCaseLitigation_02Nov2021> GettblCaseLitigation_02Nov2021s()
{
 return _tblCaseLitigation_02Nov2021Repository.GetAll();
}
public IQueryable<tblCaseLitigation_02Nov2021> GettblCaseLitigation_02Nov2021s(Expression<Func<tblCaseLitigation_02Nov2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseLitigation_02Nov2021Repository.GetMany(where);
}
public tblCaseLitigation_02Nov2021 GettblCaseLitigation_02Nov2021ById(int id)
{
 return _tblCaseLitigation_02Nov2021Repository.GetById(id);
}
public void InserttblCaseLitigation_02Nov2021(tblCaseLitigation_02Nov2021 objtblCaseLitigation_02Nov2021)
{
_tblCaseLitigation_02Nov2021Repository.Add(objtblCaseLitigation_02Nov2021);
_unitOfWork.Commit();
}
public void InsertBulktblCaseLitigation_02Nov2021(IEnumerable<tblCaseLitigation_02Nov2021> objtblCaseLitigation_02Nov2021)
{
foreach (var item in objtblCaseLitigation_02Nov2021)
{
 _tblCaseLitigation_02Nov2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseLitigation_02Nov2021(tblCaseLitigation_02Nov2021 objtblCaseLitigation_02Nov2021)
{
   _tblCaseLitigation_02Nov2021Repository.Update(objtblCaseLitigation_02Nov2021);
   _unitOfWork.Commit();
 }
public void DeletetblCaseLitigation_02Nov2021(tblCaseLitigation_02Nov2021 objtblCaseLitigation_02Nov2021)
{
    _tblCaseLitigation_02Nov2021Repository.Delete(objtblCaseLitigation_02Nov2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseLitigation_02Nov2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseLitigation_02Nov2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseLitigation_02Nov2021Repository != null)
       {
           _tblCaseLitigation_02Nov2021Repository.Dispose();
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
 ~tblCaseLitigation_02Nov2021Service()
 {
     Dispose();
 }
}
}
