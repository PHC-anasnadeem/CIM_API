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
public class ReG_Date_Update_4thJan2022Service : IReG_Date_Update_4thJan2022Service
{
private readonly IReG_Date_Update_4thJan2022Repository _ReG_Date_Update_4thJan2022Repository;
private readonly IUnitofWork _unitOfWork;
public ReG_Date_Update_4thJan2022Service(IReG_Date_Update_4thJan2022Repository objReG_Date_Update_4thJan2022Repository, IUnitofWork unitOfWork)
{
 _ReG_Date_Update_4thJan2022Repository = objReG_Date_Update_4thJan2022Repository;
 _unitOfWork = unitOfWork;
}
#region IReG_Date_Update_4thJan2022Service Members
public IEnumerable<ReG_Date_Update_4thJan2022> GetReG_Date_Update_4thJan2022s()
{
 return _ReG_Date_Update_4thJan2022Repository.GetAll();
}
public IQueryable<ReG_Date_Update_4thJan2022> GetReG_Date_Update_4thJan2022s(Expression<Func<ReG_Date_Update_4thJan2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ReG_Date_Update_4thJan2022Repository.GetMany(where);
}
public ReG_Date_Update_4thJan2022 GetReG_Date_Update_4thJan2022ById(int id)
{
 return _ReG_Date_Update_4thJan2022Repository.GetById(id);
}
public void InsertReG_Date_Update_4thJan2022(ReG_Date_Update_4thJan2022 objReG_Date_Update_4thJan2022)
{
_ReG_Date_Update_4thJan2022Repository.Add(objReG_Date_Update_4thJan2022);
_unitOfWork.Commit();
}
public void InsertBulkReG_Date_Update_4thJan2022(IEnumerable<ReG_Date_Update_4thJan2022> objReG_Date_Update_4thJan2022)
{
foreach (var item in objReG_Date_Update_4thJan2022)
{
 _ReG_Date_Update_4thJan2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateReG_Date_Update_4thJan2022(ReG_Date_Update_4thJan2022 objReG_Date_Update_4thJan2022)
{
   _ReG_Date_Update_4thJan2022Repository.Update(objReG_Date_Update_4thJan2022);
   _unitOfWork.Commit();
 }
public void DeleteReG_Date_Update_4thJan2022(ReG_Date_Update_4thJan2022 objReG_Date_Update_4thJan2022)
{
    _ReG_Date_Update_4thJan2022Repository.Delete(objReG_Date_Update_4thJan2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ReG_Date_Update_4thJan2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ReG_Date_Update_4thJan2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ReG_Date_Update_4thJan2022Repository != null)
       {
           _ReG_Date_Update_4thJan2022Repository.Dispose();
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
 ~ReG_Date_Update_4thJan2022Service()
 {
     Dispose();
 }
}
}
