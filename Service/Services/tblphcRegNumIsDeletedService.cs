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
public class tblphcRegNumIsDeletedService : ItblphcRegNumIsDeletedService
{
private readonly ItblphcRegNumIsDeletedRepository _tblphcRegNumIsDeletedRepository;
private readonly IUnitofWork _unitOfWork;
public tblphcRegNumIsDeletedService(ItblphcRegNumIsDeletedRepository objtblphcRegNumIsDeletedRepository, IUnitofWork unitOfWork)
{
 _tblphcRegNumIsDeletedRepository = objtblphcRegNumIsDeletedRepository;
 _unitOfWork = unitOfWork;
}
#region ItblphcRegNumIsDeletedService Members
public IEnumerable<tblphcRegNumIsDeleted> GettblphcRegNumIsDeleteds()
{
 return _tblphcRegNumIsDeletedRepository.GetAll();
}
public IQueryable<tblphcRegNumIsDeleted> GettblphcRegNumIsDeleteds(Expression<Func<tblphcRegNumIsDeleted, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblphcRegNumIsDeletedRepository.GetMany(where);
}
public tblphcRegNumIsDeleted GettblphcRegNumIsDeletedById(int id)
{
 return _tblphcRegNumIsDeletedRepository.GetById(id);
}
public void InserttblphcRegNumIsDeleted(tblphcRegNumIsDeleted objtblphcRegNumIsDeleted)
{
_tblphcRegNumIsDeletedRepository.Add(objtblphcRegNumIsDeleted);
_unitOfWork.Commit();
}
public void InsertBulktblphcRegNumIsDeleted(IEnumerable<tblphcRegNumIsDeleted> objtblphcRegNumIsDeleted)
{
foreach (var item in objtblphcRegNumIsDeleted)
{
 _tblphcRegNumIsDeletedRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblphcRegNumIsDeleted(tblphcRegNumIsDeleted objtblphcRegNumIsDeleted)
{
   _tblphcRegNumIsDeletedRepository.Update(objtblphcRegNumIsDeleted);
   _unitOfWork.Commit();
 }
public void DeletetblphcRegNumIsDeleted(tblphcRegNumIsDeleted objtblphcRegNumIsDeleted)
{
    _tblphcRegNumIsDeletedRepository.Delete(objtblphcRegNumIsDeleted);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblphcRegNumIsDeletedRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblphcRegNumIsDeletedRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblphcRegNumIsDeletedRepository != null)
       {
           _tblphcRegNumIsDeletedRepository.Dispose();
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
 ~tblphcRegNumIsDeletedService()
 {
     Dispose();
 }
}
}
