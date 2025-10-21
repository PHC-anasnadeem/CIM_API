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
public class latestStatuService : IlatestStatuService
{
private readonly IlatestStatuRepository _latestStatuRepository;
private readonly IUnitofWork _unitOfWork;
public latestStatuService(IlatestStatuRepository objlatestStatuRepository, IUnitofWork unitOfWork)
{
 _latestStatuRepository = objlatestStatuRepository;
 _unitOfWork = unitOfWork;
}
#region IlatestStatuService Members
public IEnumerable<latestStatu> GetlatestStatus()
{
 return _latestStatuRepository.GetAll();
}
public IQueryable<latestStatu> GetlatestStatus(Expression<Func<latestStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _latestStatuRepository.GetMany(where);
}
public latestStatu GetlatestStatuById(int id)
{
 return _latestStatuRepository.GetById(id);
}
public void InsertlatestStatu(latestStatu objlatestStatu)
{
_latestStatuRepository.Add(objlatestStatu);
_unitOfWork.Commit();
}
public void InsertBulklatestStatu(IEnumerable<latestStatu> objlatestStatu)
{
foreach (var item in objlatestStatu)
{
 _latestStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatelatestStatu(latestStatu objlatestStatu)
{
   _latestStatuRepository.Update(objlatestStatu);
   _unitOfWork.Commit();
 }
public void DeletelatestStatu(latestStatu objlatestStatu)
{
    _latestStatuRepository.Delete(objlatestStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _latestStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _latestStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_latestStatuRepository != null)
       {
           _latestStatuRepository.Dispose();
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
 ~latestStatuService()
 {
     Dispose();
 }
}
}
