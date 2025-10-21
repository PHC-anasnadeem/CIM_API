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
public class RL_Certificate_Status_Update_7thJan2021Service : IRL_Certificate_Status_Update_7thJan2021Service
{
private readonly IRL_Certificate_Status_Update_7thJan2021Repository _RL_Certificate_Status_Update_7thJan2021Repository;
private readonly IUnitofWork _unitOfWork;
public RL_Certificate_Status_Update_7thJan2021Service(IRL_Certificate_Status_Update_7thJan2021Repository objRL_Certificate_Status_Update_7thJan2021Repository, IUnitofWork unitOfWork)
{
 _RL_Certificate_Status_Update_7thJan2021Repository = objRL_Certificate_Status_Update_7thJan2021Repository;
 _unitOfWork = unitOfWork;
}
#region IRL_Certificate_Status_Update_7thJan2021Service Members
public IEnumerable<RL_Certificate_Status_Update_7thJan2021> GetRL_Certificate_Status_Update_7thJan2021s()
{
 return _RL_Certificate_Status_Update_7thJan2021Repository.GetAll();
}
public IQueryable<RL_Certificate_Status_Update_7thJan2021> GetRL_Certificate_Status_Update_7thJan2021s(Expression<Func<RL_Certificate_Status_Update_7thJan2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _RL_Certificate_Status_Update_7thJan2021Repository.GetMany(where);
}
public RL_Certificate_Status_Update_7thJan2021 GetRL_Certificate_Status_Update_7thJan2021ById(int id)
{
 return _RL_Certificate_Status_Update_7thJan2021Repository.GetById(id);
}
public void InsertRL_Certificate_Status_Update_7thJan2021(RL_Certificate_Status_Update_7thJan2021 objRL_Certificate_Status_Update_7thJan2021)
{
_RL_Certificate_Status_Update_7thJan2021Repository.Add(objRL_Certificate_Status_Update_7thJan2021);
_unitOfWork.Commit();
}
public void InsertBulkRL_Certificate_Status_Update_7thJan2021(IEnumerable<RL_Certificate_Status_Update_7thJan2021> objRL_Certificate_Status_Update_7thJan2021)
{
foreach (var item in objRL_Certificate_Status_Update_7thJan2021)
{
 _RL_Certificate_Status_Update_7thJan2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateRL_Certificate_Status_Update_7thJan2021(RL_Certificate_Status_Update_7thJan2021 objRL_Certificate_Status_Update_7thJan2021)
{
   _RL_Certificate_Status_Update_7thJan2021Repository.Update(objRL_Certificate_Status_Update_7thJan2021);
   _unitOfWork.Commit();
 }
public void DeleteRL_Certificate_Status_Update_7thJan2021(RL_Certificate_Status_Update_7thJan2021 objRL_Certificate_Status_Update_7thJan2021)
{
    _RL_Certificate_Status_Update_7thJan2021Repository.Delete(objRL_Certificate_Status_Update_7thJan2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _RL_Certificate_Status_Update_7thJan2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _RL_Certificate_Status_Update_7thJan2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_RL_Certificate_Status_Update_7thJan2021Repository != null)
       {
           _RL_Certificate_Status_Update_7thJan2021Repository.Dispose();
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
 ~RL_Certificate_Status_Update_7thJan2021Service()
 {
     Dispose();
 }
}
}
