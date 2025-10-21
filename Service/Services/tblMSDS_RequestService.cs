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
public class tblMSDS_RequestService : ItblMSDS_RequestService
{
private readonly ItblMSDS_RequestRepository _tblMSDS_RequestRepository;
private readonly IUnitofWork _unitOfWork;
public tblMSDS_RequestService(ItblMSDS_RequestRepository objtblMSDS_RequestRepository, IUnitofWork unitOfWork)
{
 _tblMSDS_RequestRepository = objtblMSDS_RequestRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMSDS_RequestService Members
public IEnumerable<tblMSDS_Request> GettblMSDS_Requests()
{
 return _tblMSDS_RequestRepository.GetAll();
}
public IQueryable<tblMSDS_Request> GettblMSDS_Requests(Expression<Func<tblMSDS_Request, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMSDS_RequestRepository.GetMany(where);
}
public tblMSDS_Request GettblMSDS_RequestById(int id)
{
 return _tblMSDS_RequestRepository.GetById(id);
}
public void InserttblMSDS_Request(tblMSDS_Request objtblMSDS_Request)
{
_tblMSDS_RequestRepository.Add(objtblMSDS_Request);
_unitOfWork.Commit();
}
public void InsertBulktblMSDS_Request(IEnumerable<tblMSDS_Request> objtblMSDS_Request)
{
foreach (var item in objtblMSDS_Request)
{
 _tblMSDS_RequestRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMSDS_Request(tblMSDS_Request objtblMSDS_Request)
{
   _tblMSDS_RequestRepository.Update(objtblMSDS_Request);
   _unitOfWork.Commit();
 }
public void DeletetblMSDS_Request(tblMSDS_Request objtblMSDS_Request)
{
    _tblMSDS_RequestRepository.Delete(objtblMSDS_Request);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMSDS_RequestRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMSDS_RequestRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMSDS_RequestRepository != null)
       {
           _tblMSDS_RequestRepository.Dispose();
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
 ~tblMSDS_RequestService()
 {
     Dispose();
 }
}
}
