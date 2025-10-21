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
public class tblphcRegNumNotDeletedService : ItblphcRegNumNotDeletedService
{
private readonly ItblphcRegNumNotDeletedRepository _tblphcRegNumNotDeletedRepository;
private readonly IUnitofWork _unitOfWork;
public tblphcRegNumNotDeletedService(ItblphcRegNumNotDeletedRepository objtblphcRegNumNotDeletedRepository, IUnitofWork unitOfWork)
{
 _tblphcRegNumNotDeletedRepository = objtblphcRegNumNotDeletedRepository;
 _unitOfWork = unitOfWork;
}
#region ItblphcRegNumNotDeletedService Members
public IEnumerable<tblphcRegNumNotDeleted> GettblphcRegNumNotDeleteds()
{
 return _tblphcRegNumNotDeletedRepository.GetAll();
}
public IQueryable<tblphcRegNumNotDeleted> GettblphcRegNumNotDeleteds(Expression<Func<tblphcRegNumNotDeleted, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblphcRegNumNotDeletedRepository.GetMany(where);
}
public tblphcRegNumNotDeleted GettblphcRegNumNotDeletedById(int id)
{
 return _tblphcRegNumNotDeletedRepository.GetById(id);
}
public void InserttblphcRegNumNotDeleted(tblphcRegNumNotDeleted objtblphcRegNumNotDeleted)
{
_tblphcRegNumNotDeletedRepository.Add(objtblphcRegNumNotDeleted);
_unitOfWork.Commit();
}
public void InsertBulktblphcRegNumNotDeleted(IEnumerable<tblphcRegNumNotDeleted> objtblphcRegNumNotDeleted)
{
foreach (var item in objtblphcRegNumNotDeleted)
{
 _tblphcRegNumNotDeletedRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblphcRegNumNotDeleted(tblphcRegNumNotDeleted objtblphcRegNumNotDeleted)
{
   _tblphcRegNumNotDeletedRepository.Update(objtblphcRegNumNotDeleted);
   _unitOfWork.Commit();
 }
public void DeletetblphcRegNumNotDeleted(tblphcRegNumNotDeleted objtblphcRegNumNotDeleted)
{
    _tblphcRegNumNotDeletedRepository.Delete(objtblphcRegNumNotDeleted);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblphcRegNumNotDeletedRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblphcRegNumNotDeletedRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblphcRegNumNotDeletedRepository != null)
       {
           _tblphcRegNumNotDeletedRepository.Dispose();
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
 ~tblphcRegNumNotDeletedService()
 {
     Dispose();
 }
}
}
