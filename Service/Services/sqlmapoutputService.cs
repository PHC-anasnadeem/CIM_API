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
public class sqlmapoutputService : IsqlmapoutputService
{
private readonly IsqlmapoutputRepository _sqlmapoutputRepository;
private readonly IUnitofWork _unitOfWork;
public sqlmapoutputService(IsqlmapoutputRepository objsqlmapoutputRepository, IUnitofWork unitOfWork)
{
 _sqlmapoutputRepository = objsqlmapoutputRepository;
 _unitOfWork = unitOfWork;
}
#region IsqlmapoutputService Members
public IEnumerable<sqlmapoutput> Getsqlmapoutputs()
{
 return _sqlmapoutputRepository.GetAll();
}
public IQueryable<sqlmapoutput> Getsqlmapoutputs(Expression<Func<sqlmapoutput, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _sqlmapoutputRepository.GetMany(where);
}
public sqlmapoutput GetsqlmapoutputById(int id)
{
 return _sqlmapoutputRepository.GetById(id);
}
public void Insertsqlmapoutput(sqlmapoutput objsqlmapoutput)
{
_sqlmapoutputRepository.Add(objsqlmapoutput);
_unitOfWork.Commit();
}
public void InsertBulksqlmapoutput(IEnumerable<sqlmapoutput> objsqlmapoutput)
{
foreach (var item in objsqlmapoutput)
{
 _sqlmapoutputRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatesqlmapoutput(sqlmapoutput objsqlmapoutput)
{
   _sqlmapoutputRepository.Update(objsqlmapoutput);
   _unitOfWork.Commit();
 }
public void Deletesqlmapoutput(sqlmapoutput objsqlmapoutput)
{
    _sqlmapoutputRepository.Delete(objsqlmapoutput);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _sqlmapoutputRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _sqlmapoutputRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_sqlmapoutputRepository != null)
       {
           _sqlmapoutputRepository.Dispose();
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
 ~sqlmapoutputService()
 {
     Dispose();
 }
}
}
