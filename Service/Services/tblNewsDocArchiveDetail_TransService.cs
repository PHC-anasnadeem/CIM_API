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
public class tblNewsDocArchiveDetail_TransService : ItblNewsDocArchiveDetail_TransService
{
private readonly ItblNewsDocArchiveDetail_TransRepository _tblNewsDocArchiveDetail_TransRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsDocArchiveDetail_TransService(ItblNewsDocArchiveDetail_TransRepository objtblNewsDocArchiveDetail_TransRepository, IUnitofWork unitOfWork)
{
 _tblNewsDocArchiveDetail_TransRepository = objtblNewsDocArchiveDetail_TransRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsDocArchiveDetail_TransService Members
public IEnumerable<tblNewsDocArchiveDetail_Trans> GettblNewsDocArchiveDetail_Transs()
{
 return _tblNewsDocArchiveDetail_TransRepository.GetAll();
}
public IQueryable<tblNewsDocArchiveDetail_Trans> GettblNewsDocArchiveDetail_Transs(Expression<Func<tblNewsDocArchiveDetail_Trans, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsDocArchiveDetail_TransRepository.GetMany(where);
}
public tblNewsDocArchiveDetail_Trans GettblNewsDocArchiveDetail_TransById(int id)
{
 return _tblNewsDocArchiveDetail_TransRepository.GetById(id);
}
public void InserttblNewsDocArchiveDetail_Trans(tblNewsDocArchiveDetail_Trans objtblNewsDocArchiveDetail_Trans)
{
_tblNewsDocArchiveDetail_TransRepository.Add(objtblNewsDocArchiveDetail_Trans);
_unitOfWork.Commit();
}
public void InsertBulktblNewsDocArchiveDetail_Trans(IEnumerable<tblNewsDocArchiveDetail_Trans> objtblNewsDocArchiveDetail_Trans)
{
foreach (var item in objtblNewsDocArchiveDetail_Trans)
{
 _tblNewsDocArchiveDetail_TransRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsDocArchiveDetail_Trans(tblNewsDocArchiveDetail_Trans objtblNewsDocArchiveDetail_Trans)
{
   _tblNewsDocArchiveDetail_TransRepository.Update(objtblNewsDocArchiveDetail_Trans);
   _unitOfWork.Commit();
 }
public void DeletetblNewsDocArchiveDetail_Trans(tblNewsDocArchiveDetail_Trans objtblNewsDocArchiveDetail_Trans)
{
    _tblNewsDocArchiveDetail_TransRepository.Delete(objtblNewsDocArchiveDetail_Trans);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsDocArchiveDetail_TransRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsDocArchiveDetail_TransRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsDocArchiveDetail_TransRepository != null)
       {
           _tblNewsDocArchiveDetail_TransRepository.Dispose();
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
 ~tblNewsDocArchiveDetail_TransService()
 {
     Dispose();
 }
}
}
