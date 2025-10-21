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
public class LIST1Load_Service : ILIST1Load_Service
{
private readonly ILIST1Load_Repository _LIST1Load_Repository;
private readonly IUnitofWork _unitOfWork;
public LIST1Load_Service(ILIST1Load_Repository objLIST1Load_Repository, IUnitofWork unitOfWork)
{
 _LIST1Load_Repository = objLIST1Load_Repository;
 _unitOfWork = unitOfWork;
}
#region ILIST1Load_Service Members
public IEnumerable<LIST1Load_> GetLIST1Load_s()
{
 return _LIST1Load_Repository.GetAll();
}
public IQueryable<LIST1Load_> GetLIST1Load_s(Expression<Func<LIST1Load_, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LIST1Load_Repository.GetMany(where);
}
public LIST1Load_ GetLIST1Load_ById(int id)
{
 return _LIST1Load_Repository.GetById(id);
}
public void InsertLIST1Load_(LIST1Load_ objLIST1Load_)
{
_LIST1Load_Repository.Add(objLIST1Load_);
_unitOfWork.Commit();
}
public void InsertBulkLIST1Load_(IEnumerable<LIST1Load_> objLIST1Load_)
{
foreach (var item in objLIST1Load_)
{
 _LIST1Load_Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLIST1Load_(LIST1Load_ objLIST1Load_)
{
   _LIST1Load_Repository.Update(objLIST1Load_);
   _unitOfWork.Commit();
 }
public void DeleteLIST1Load_(LIST1Load_ objLIST1Load_)
{
    _LIST1Load_Repository.Delete(objLIST1Load_);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LIST1Load_Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LIST1Load_Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LIST1Load_Repository != null)
       {
           _LIST1Load_Repository.Dispose();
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
 ~LIST1Load_Service()
 {
     Dispose();
 }
}
}
