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
public class PL_Date_Update_7thJan2022_Service : IPL_Date_Update_7thJan2022_Service
{
private readonly IPL_Date_Update_7thJan2022_Repository _PL_Date_Update_7thJan2022_Repository;
private readonly IUnitofWork _unitOfWork;
public PL_Date_Update_7thJan2022_Service(IPL_Date_Update_7thJan2022_Repository objPL_Date_Update_7thJan2022_Repository, IUnitofWork unitOfWork)
{
 _PL_Date_Update_7thJan2022_Repository = objPL_Date_Update_7thJan2022_Repository;
 _unitOfWork = unitOfWork;
}
#region IPL_Date_Update_7thJan2022_Service Members
public IEnumerable<PL_Date_Update_7thJan2022_> GetPL_Date_Update_7thJan2022_s()
{
 return _PL_Date_Update_7thJan2022_Repository.GetAll();
}
public IQueryable<PL_Date_Update_7thJan2022_> GetPL_Date_Update_7thJan2022_s(Expression<Func<PL_Date_Update_7thJan2022_, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _PL_Date_Update_7thJan2022_Repository.GetMany(where);
}
public PL_Date_Update_7thJan2022_ GetPL_Date_Update_7thJan2022_ById(int id)
{
 return _PL_Date_Update_7thJan2022_Repository.GetById(id);
}
public void InsertPL_Date_Update_7thJan2022_(PL_Date_Update_7thJan2022_ objPL_Date_Update_7thJan2022_)
{
_PL_Date_Update_7thJan2022_Repository.Add(objPL_Date_Update_7thJan2022_);
_unitOfWork.Commit();
}
public void InsertBulkPL_Date_Update_7thJan2022_(IEnumerable<PL_Date_Update_7thJan2022_> objPL_Date_Update_7thJan2022_)
{
foreach (var item in objPL_Date_Update_7thJan2022_)
{
 _PL_Date_Update_7thJan2022_Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePL_Date_Update_7thJan2022_(PL_Date_Update_7thJan2022_ objPL_Date_Update_7thJan2022_)
{
   _PL_Date_Update_7thJan2022_Repository.Update(objPL_Date_Update_7thJan2022_);
   _unitOfWork.Commit();
 }
public void DeletePL_Date_Update_7thJan2022_(PL_Date_Update_7thJan2022_ objPL_Date_Update_7thJan2022_)
{
    _PL_Date_Update_7thJan2022_Repository.Delete(objPL_Date_Update_7thJan2022_);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _PL_Date_Update_7thJan2022_Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _PL_Date_Update_7thJan2022_Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_PL_Date_Update_7thJan2022_Repository != null)
       {
           _PL_Date_Update_7thJan2022_Repository.Dispose();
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
 ~PL_Date_Update_7thJan2022_Service()
 {
     Dispose();
 }
}
}
