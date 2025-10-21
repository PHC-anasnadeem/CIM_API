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
public class tblUpdateRegLevel2Service : ItblUpdateRegLevel2Service
{
private readonly ItblUpdateRegLevel2Repository _tblUpdateRegLevel2Repository;
private readonly IUnitofWork _unitOfWork;
public tblUpdateRegLevel2Service(ItblUpdateRegLevel2Repository objtblUpdateRegLevel2Repository, IUnitofWork unitOfWork)
{
 _tblUpdateRegLevel2Repository = objtblUpdateRegLevel2Repository;
 _unitOfWork = unitOfWork;
}
#region ItblUpdateRegLevel2Service Members
public IEnumerable<tblUpdateRegLevel2> GettblUpdateRegLevel2s()
{
 return _tblUpdateRegLevel2Repository.GetAll();
}
public IQueryable<tblUpdateRegLevel2> GettblUpdateRegLevel2s(Expression<Func<tblUpdateRegLevel2, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblUpdateRegLevel2Repository.GetMany(where);
}
public tblUpdateRegLevel2 GettblUpdateRegLevel2ById(int id)
{
 return _tblUpdateRegLevel2Repository.GetById(id);
}
public void InserttblUpdateRegLevel2(tblUpdateRegLevel2 objtblUpdateRegLevel2)
{
_tblUpdateRegLevel2Repository.Add(objtblUpdateRegLevel2);
_unitOfWork.Commit();
}
public void InsertBulktblUpdateRegLevel2(IEnumerable<tblUpdateRegLevel2> objtblUpdateRegLevel2)
{
foreach (var item in objtblUpdateRegLevel2)
{
 _tblUpdateRegLevel2Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblUpdateRegLevel2(tblUpdateRegLevel2 objtblUpdateRegLevel2)
{
   _tblUpdateRegLevel2Repository.Update(objtblUpdateRegLevel2);
   _unitOfWork.Commit();
 }
public void DeletetblUpdateRegLevel2(tblUpdateRegLevel2 objtblUpdateRegLevel2)
{
    _tblUpdateRegLevel2Repository.Delete(objtblUpdateRegLevel2);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblUpdateRegLevel2Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblUpdateRegLevel2Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblUpdateRegLevel2Repository != null)
       {
           _tblUpdateRegLevel2Repository.Dispose();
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
 ~tblUpdateRegLevel2Service()
 {
     Dispose();
 }
}
}
