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
public class tblDespatchService : ItblDespatchService
{
private readonly ItblDespatchRepository _tblDespatchRepository;
private readonly IUnitofWork _unitOfWork;
public tblDespatchService(ItblDespatchRepository objtblDespatchRepository, IUnitofWork unitOfWork)
{
 _tblDespatchRepository = objtblDespatchRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDespatchService Members
public IEnumerable<tblDespatch> GettblDespatchs()
{
 return _tblDespatchRepository.GetAll();
}
public IQueryable<tblDespatch> GettblDespatchs(Expression<Func<tblDespatch, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDespatchRepository.GetMany(where);
}
public tblDespatch GettblDespatchById(int id)
{
 return _tblDespatchRepository.GetById(id);
}
public void InserttblDespatch(tblDespatch objtblDespatch)
{
_tblDespatchRepository.Add(objtblDespatch);
_unitOfWork.Commit();
}
public void InsertBulktblDespatch(IEnumerable<tblDespatch> objtblDespatch)
{
foreach (var item in objtblDespatch)
{
 _tblDespatchRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDespatch(tblDespatch objtblDespatch)
{
   _tblDespatchRepository.Update(objtblDespatch);
   _unitOfWork.Commit();
 }
public void DeletetblDespatch(tblDespatch objtblDespatch)
{
    _tblDespatchRepository.Delete(objtblDespatch);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDespatchRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDespatchRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDespatchRepository != null)
       {
           _tblDespatchRepository.Dispose();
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
 ~tblDespatchService()
 {
     Dispose();
 }
}
}
