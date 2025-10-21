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
public class LIST2Load_Service : ILIST2Load_Service
{
private readonly ILIST2Load_Repository _LIST2Load_Repository;
private readonly IUnitofWork _unitOfWork;
public LIST2Load_Service(ILIST2Load_Repository objLIST2Load_Repository, IUnitofWork unitOfWork)
{
 _LIST2Load_Repository = objLIST2Load_Repository;
 _unitOfWork = unitOfWork;
}
#region ILIST2Load_Service Members
public IEnumerable<LIST2Load_> GetLIST2Load_s()
{
 return _LIST2Load_Repository.GetAll();
}
public IQueryable<LIST2Load_> GetLIST2Load_s(Expression<Func<LIST2Load_, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LIST2Load_Repository.GetMany(where);
}
public LIST2Load_ GetLIST2Load_ById(int id)
{
 return _LIST2Load_Repository.GetById(id);
}
public void InsertLIST2Load_(LIST2Load_ objLIST2Load_)
{
_LIST2Load_Repository.Add(objLIST2Load_);
_unitOfWork.Commit();
}
public void InsertBulkLIST2Load_(IEnumerable<LIST2Load_> objLIST2Load_)
{
foreach (var item in objLIST2Load_)
{
 _LIST2Load_Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLIST2Load_(LIST2Load_ objLIST2Load_)
{
   _LIST2Load_Repository.Update(objLIST2Load_);
   _unitOfWork.Commit();
 }
public void DeleteLIST2Load_(LIST2Load_ objLIST2Load_)
{
    _LIST2Load_Repository.Delete(objLIST2Load_);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LIST2Load_Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LIST2Load_Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LIST2Load_Repository != null)
       {
           _LIST2Load_Repository.Dispose();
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
 ~LIST2Load_Service()
 {
     Dispose();
 }
}
}
