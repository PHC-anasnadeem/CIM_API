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
public class Sheet1_Service : ISheet1_Service
{
private readonly ISheet1_Repository _Sheet1_Repository;
private readonly IUnitofWork _unitOfWork;
public Sheet1_Service(ISheet1_Repository objSheet1_Repository, IUnitofWork unitOfWork)
{
 _Sheet1_Repository = objSheet1_Repository;
 _unitOfWork = unitOfWork;
}
#region ISheet1_Service Members
public IEnumerable<Sheet1_> GetSheet1_s()
{
 return _Sheet1_Repository.GetAll();
}
public IQueryable<Sheet1_> GetSheet1_s(Expression<Func<Sheet1_, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Sheet1_Repository.GetMany(where);
}
public Sheet1_ GetSheet1_ById(int id)
{
 return _Sheet1_Repository.GetById(id);
}
public void InsertSheet1_(Sheet1_ objSheet1_)
{
_Sheet1_Repository.Add(objSheet1_);
_unitOfWork.Commit();
}
public void InsertBulkSheet1_(IEnumerable<Sheet1_> objSheet1_)
{
foreach (var item in objSheet1_)
{
 _Sheet1_Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateSheet1_(Sheet1_ objSheet1_)
{
   _Sheet1_Repository.Update(objSheet1_);
   _unitOfWork.Commit();
 }
public void DeleteSheet1_(Sheet1_ objSheet1_)
{
    _Sheet1_Repository.Delete(objSheet1_);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Sheet1_Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Sheet1_Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Sheet1_Repository != null)
       {
           _Sheet1_Repository.Dispose();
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
 ~Sheet1_Service()
 {
     Dispose();
 }
}
}
