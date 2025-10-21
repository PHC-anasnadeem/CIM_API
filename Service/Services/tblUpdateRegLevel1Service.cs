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
public class tblUpdateRegLevel1Service : ItblUpdateRegLevel1Service
{
private readonly ItblUpdateRegLevel1Repository _tblUpdateRegLevel1Repository;
private readonly IUnitofWork _unitOfWork;
public tblUpdateRegLevel1Service(ItblUpdateRegLevel1Repository objtblUpdateRegLevel1Repository, IUnitofWork unitOfWork)
{
 _tblUpdateRegLevel1Repository = objtblUpdateRegLevel1Repository;
 _unitOfWork = unitOfWork;
}
#region ItblUpdateRegLevel1Service Members
public IEnumerable<tblUpdateRegLevel1> GettblUpdateRegLevel1s()
{
 return _tblUpdateRegLevel1Repository.GetAll();
}
public IQueryable<tblUpdateRegLevel1> GettblUpdateRegLevel1s(Expression<Func<tblUpdateRegLevel1, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblUpdateRegLevel1Repository.GetMany(where);
}
public tblUpdateRegLevel1 GettblUpdateRegLevel1ById(int id)
{
 return _tblUpdateRegLevel1Repository.GetById(id);
}
public void InserttblUpdateRegLevel1(tblUpdateRegLevel1 objtblUpdateRegLevel1)
{
_tblUpdateRegLevel1Repository.Add(objtblUpdateRegLevel1);
_unitOfWork.Commit();
}
public void InsertBulktblUpdateRegLevel1(IEnumerable<tblUpdateRegLevel1> objtblUpdateRegLevel1)
{
foreach (var item in objtblUpdateRegLevel1)
{
 _tblUpdateRegLevel1Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblUpdateRegLevel1(tblUpdateRegLevel1 objtblUpdateRegLevel1)
{
   _tblUpdateRegLevel1Repository.Update(objtblUpdateRegLevel1);
   _unitOfWork.Commit();
 }
public void DeletetblUpdateRegLevel1(tblUpdateRegLevel1 objtblUpdateRegLevel1)
{
    _tblUpdateRegLevel1Repository.Delete(objtblUpdateRegLevel1);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblUpdateRegLevel1Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblUpdateRegLevel1Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblUpdateRegLevel1Repository != null)
       {
           _tblUpdateRegLevel1Repository.Dispose();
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
 ~tblUpdateRegLevel1Service()
 {
     Dispose();
 }
}
}
