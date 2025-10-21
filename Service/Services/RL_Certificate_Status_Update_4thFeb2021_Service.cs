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
public class RL_Certificate_Status_Update_4thFeb2021_Service : IRL_Certificate_Status_Update_4thFeb2021_Service
{
private readonly IRL_Certificate_Status_Update_4thFeb2021_Repository _RL_Certificate_Status_Update_4thFeb2021_Repository;
private readonly IUnitofWork _unitOfWork;
public RL_Certificate_Status_Update_4thFeb2021_Service(IRL_Certificate_Status_Update_4thFeb2021_Repository objRL_Certificate_Status_Update_4thFeb2021_Repository, IUnitofWork unitOfWork)
{
 _RL_Certificate_Status_Update_4thFeb2021_Repository = objRL_Certificate_Status_Update_4thFeb2021_Repository;
 _unitOfWork = unitOfWork;
}
#region IRL_Certificate_Status_Update_4thFeb2021_Service Members
public IEnumerable<RL_Certificate_Status_Update_4thFeb2021_> GetRL_Certificate_Status_Update_4thFeb2021_s()
{
 return _RL_Certificate_Status_Update_4thFeb2021_Repository.GetAll();
}
public IQueryable<RL_Certificate_Status_Update_4thFeb2021_> GetRL_Certificate_Status_Update_4thFeb2021_s(Expression<Func<RL_Certificate_Status_Update_4thFeb2021_, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _RL_Certificate_Status_Update_4thFeb2021_Repository.GetMany(where);
}
public RL_Certificate_Status_Update_4thFeb2021_ GetRL_Certificate_Status_Update_4thFeb2021_ById(int id)
{
 return _RL_Certificate_Status_Update_4thFeb2021_Repository.GetById(id);
}
public void InsertRL_Certificate_Status_Update_4thFeb2021_(RL_Certificate_Status_Update_4thFeb2021_ objRL_Certificate_Status_Update_4thFeb2021_)
{
_RL_Certificate_Status_Update_4thFeb2021_Repository.Add(objRL_Certificate_Status_Update_4thFeb2021_);
_unitOfWork.Commit();
}
public void InsertBulkRL_Certificate_Status_Update_4thFeb2021_(IEnumerable<RL_Certificate_Status_Update_4thFeb2021_> objRL_Certificate_Status_Update_4thFeb2021_)
{
foreach (var item in objRL_Certificate_Status_Update_4thFeb2021_)
{
 _RL_Certificate_Status_Update_4thFeb2021_Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateRL_Certificate_Status_Update_4thFeb2021_(RL_Certificate_Status_Update_4thFeb2021_ objRL_Certificate_Status_Update_4thFeb2021_)
{
   _RL_Certificate_Status_Update_4thFeb2021_Repository.Update(objRL_Certificate_Status_Update_4thFeb2021_);
   _unitOfWork.Commit();
 }
public void DeleteRL_Certificate_Status_Update_4thFeb2021_(RL_Certificate_Status_Update_4thFeb2021_ objRL_Certificate_Status_Update_4thFeb2021_)
{
    _RL_Certificate_Status_Update_4thFeb2021_Repository.Delete(objRL_Certificate_Status_Update_4thFeb2021_);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _RL_Certificate_Status_Update_4thFeb2021_Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _RL_Certificate_Status_Update_4thFeb2021_Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_RL_Certificate_Status_Update_4thFeb2021_Repository != null)
       {
           _RL_Certificate_Status_Update_4thFeb2021_Repository.Dispose();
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
 ~RL_Certificate_Status_Update_4thFeb2021_Service()
 {
     Dispose();
 }
}
}
