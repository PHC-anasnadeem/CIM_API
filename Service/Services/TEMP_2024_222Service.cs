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
public class TEMP_2024_222Service : ITEMP_2024_222Service
{
private readonly ITEMP_2024_222Repository _TEMP_2024_222Repository;
private readonly IUnitofWork _unitOfWork;
public TEMP_2024_222Service(ITEMP_2024_222Repository objTEMP_2024_222Repository, IUnitofWork unitOfWork)
{
 _TEMP_2024_222Repository = objTEMP_2024_222Repository;
 _unitOfWork = unitOfWork;
}
#region ITEMP_2024_222Service Members
public IEnumerable<TEMP_2024_222> GetTEMP_2024_222s()
{
 return _TEMP_2024_222Repository.GetAll();
}
public IQueryable<TEMP_2024_222> GetTEMP_2024_222s(Expression<Func<TEMP_2024_222, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _TEMP_2024_222Repository.GetMany(where);
}
public TEMP_2024_222 GetTEMP_2024_222ById(int id)
{
 return _TEMP_2024_222Repository.GetById(id);
}
public void InsertTEMP_2024_222(TEMP_2024_222 objTEMP_2024_222)
{
_TEMP_2024_222Repository.Add(objTEMP_2024_222);
_unitOfWork.Commit();
}
public void InsertBulkTEMP_2024_222(IEnumerable<TEMP_2024_222> objTEMP_2024_222)
{
foreach (var item in objTEMP_2024_222)
{
 _TEMP_2024_222Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateTEMP_2024_222(TEMP_2024_222 objTEMP_2024_222)
{
   _TEMP_2024_222Repository.Update(objTEMP_2024_222);
   _unitOfWork.Commit();
 }
public void DeleteTEMP_2024_222(TEMP_2024_222 objTEMP_2024_222)
{
    _TEMP_2024_222Repository.Delete(objTEMP_2024_222);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _TEMP_2024_222Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _TEMP_2024_222Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_TEMP_2024_222Repository != null)
       {
           _TEMP_2024_222Repository.Dispose();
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
 ~TEMP_2024_222Service()
 {
     Dispose();
 }
}
}
