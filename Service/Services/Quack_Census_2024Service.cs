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
public class Quack_Census_2024Service : IQuack_Census_2024Service
{
private readonly IQuack_Census_2024Repository _Quack_Census_2024Repository;
private readonly IUnitofWork _unitOfWork;
public Quack_Census_2024Service(IQuack_Census_2024Repository objQuack_Census_2024Repository, IUnitofWork unitOfWork)
{
 _Quack_Census_2024Repository = objQuack_Census_2024Repository;
 _unitOfWork = unitOfWork;
}
#region IQuack_Census_2024Service Members
public IEnumerable<Quack_Census_2024> GetQuack_Census_2024s()
{
 return _Quack_Census_2024Repository.GetAll();
}
public IQueryable<Quack_Census_2024> GetQuack_Census_2024s(Expression<Func<Quack_Census_2024, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Quack_Census_2024Repository.GetMany(where);
}
public Quack_Census_2024 GetQuack_Census_2024ById(int id)
{
 return _Quack_Census_2024Repository.GetById(id);
}
public void InsertQuack_Census_2024(Quack_Census_2024 objQuack_Census_2024)
{
_Quack_Census_2024Repository.Add(objQuack_Census_2024);
_unitOfWork.Commit();
}
public void InsertBulkQuack_Census_2024(IEnumerable<Quack_Census_2024> objQuack_Census_2024)
{
foreach (var item in objQuack_Census_2024)
{
 _Quack_Census_2024Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateQuack_Census_2024(Quack_Census_2024 objQuack_Census_2024)
{
   _Quack_Census_2024Repository.Update(objQuack_Census_2024);
   _unitOfWork.Commit();
 }
public void DeleteQuack_Census_2024(Quack_Census_2024 objQuack_Census_2024)
{
    _Quack_Census_2024Repository.Delete(objQuack_Census_2024);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Quack_Census_2024Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Quack_Census_2024Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Quack_Census_2024Repository != null)
       {
           _Quack_Census_2024Repository.Dispose();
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
 ~Quack_Census_2024Service()
 {
     Dispose();
 }
}
}
