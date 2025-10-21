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
public class tblComplaint_unRegisteredService : ItblComplaint_unRegisteredService
{
private readonly ItblComplaint_unRegisteredRepository _tblComplaint_unRegisteredRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_unRegisteredService(ItblComplaint_unRegisteredRepository objtblComplaint_unRegisteredRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_unRegisteredRepository = objtblComplaint_unRegisteredRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_unRegisteredService Members
public IEnumerable<tblComplaint_unRegistered> GettblComplaint_unRegistereds()
{
 return _tblComplaint_unRegisteredRepository.GetAll();
}
public IQueryable<tblComplaint_unRegistered> GettblComplaint_unRegistereds(Expression<Func<tblComplaint_unRegistered, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_unRegisteredRepository.GetMany(where);
}
public tblComplaint_unRegistered GettblComplaint_unRegisteredById(int id)
{
 return _tblComplaint_unRegisteredRepository.GetById(id);
}
public void InserttblComplaint_unRegistered(tblComplaint_unRegistered objtblComplaint_unRegistered)
{
_tblComplaint_unRegisteredRepository.Add(objtblComplaint_unRegistered);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_unRegistered(IEnumerable<tblComplaint_unRegistered> objtblComplaint_unRegistered)
{
foreach (var item in objtblComplaint_unRegistered)
{
 _tblComplaint_unRegisteredRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_unRegistered(tblComplaint_unRegistered objtblComplaint_unRegistered)
{
   _tblComplaint_unRegisteredRepository.Update(objtblComplaint_unRegistered);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_unRegistered(tblComplaint_unRegistered objtblComplaint_unRegistered)
{
    _tblComplaint_unRegisteredRepository.Delete(objtblComplaint_unRegistered);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_unRegisteredRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_unRegisteredRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_unRegisteredRepository != null)
       {
           _tblComplaint_unRegisteredRepository.Dispose();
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
 ~tblComplaint_unRegisteredService()
 {
     Dispose();
 }
}
}
