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
public class PWS_5863Service : IPWS_5863Service
{
private readonly IPWS_5863Repository _PWS_5863Repository;
private readonly IUnitofWork _unitOfWork;
public PWS_5863Service(IPWS_5863Repository objPWS_5863Repository, IUnitofWork unitOfWork)
{
 _PWS_5863Repository = objPWS_5863Repository;
 _unitOfWork = unitOfWork;
}
#region IPWS_5863Service Members
public IEnumerable<PWS_5863> GetPWS_5863s()
{
 return _PWS_5863Repository.GetAll();
}
public IQueryable<PWS_5863> GetPWS_5863s(Expression<Func<PWS_5863, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _PWS_5863Repository.GetMany(where);
}
public PWS_5863 GetPWS_5863ById(int id)
{
 return _PWS_5863Repository.GetById(id);
}
public void InsertPWS_5863(PWS_5863 objPWS_5863)
{
_PWS_5863Repository.Add(objPWS_5863);
_unitOfWork.Commit();
}
public void InsertBulkPWS_5863(IEnumerable<PWS_5863> objPWS_5863)
{
foreach (var item in objPWS_5863)
{
 _PWS_5863Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePWS_5863(PWS_5863 objPWS_5863)
{
   _PWS_5863Repository.Update(objPWS_5863);
   _unitOfWork.Commit();
 }
public void DeletePWS_5863(PWS_5863 objPWS_5863)
{
    _PWS_5863Repository.Delete(objPWS_5863);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _PWS_5863Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _PWS_5863Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_PWS_5863Repository != null)
       {
           _PWS_5863Repository.Dispose();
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
 ~PWS_5863Service()
 {
     Dispose();
 }
}
}
