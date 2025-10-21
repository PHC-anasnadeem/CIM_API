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
public class tblPhoneCallsFinalIdService : ItblPhoneCallsFinalIdService
{
private readonly ItblPhoneCallsFinalIdRepository _tblPhoneCallsFinalIdRepository;
private readonly IUnitofWork _unitOfWork;
public tblPhoneCallsFinalIdService(ItblPhoneCallsFinalIdRepository objtblPhoneCallsFinalIdRepository, IUnitofWork unitOfWork)
{
 _tblPhoneCallsFinalIdRepository = objtblPhoneCallsFinalIdRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPhoneCallsFinalIdService Members
public IEnumerable<tblPhoneCallsFinalId> GettblPhoneCallsFinalIds()
{
 return _tblPhoneCallsFinalIdRepository.GetAll();
}
public IQueryable<tblPhoneCallsFinalId> GettblPhoneCallsFinalIds(Expression<Func<tblPhoneCallsFinalId, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPhoneCallsFinalIdRepository.GetMany(where);
}
public tblPhoneCallsFinalId GettblPhoneCallsFinalIdById(int id)
{
 return _tblPhoneCallsFinalIdRepository.GetById(id);
}
public void InserttblPhoneCallsFinalId(tblPhoneCallsFinalId objtblPhoneCallsFinalId)
{
_tblPhoneCallsFinalIdRepository.Add(objtblPhoneCallsFinalId);
_unitOfWork.Commit();
}
public void InsertBulktblPhoneCallsFinalId(IEnumerable<tblPhoneCallsFinalId> objtblPhoneCallsFinalId)
{
foreach (var item in objtblPhoneCallsFinalId)
{
 _tblPhoneCallsFinalIdRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPhoneCallsFinalId(tblPhoneCallsFinalId objtblPhoneCallsFinalId)
{
   _tblPhoneCallsFinalIdRepository.Update(objtblPhoneCallsFinalId);
   _unitOfWork.Commit();
 }
public void DeletetblPhoneCallsFinalId(tblPhoneCallsFinalId objtblPhoneCallsFinalId)
{
    _tblPhoneCallsFinalIdRepository.Delete(objtblPhoneCallsFinalId);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPhoneCallsFinalIdRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPhoneCallsFinalIdRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPhoneCallsFinalIdRepository != null)
       {
           _tblPhoneCallsFinalIdRepository.Dispose();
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
 ~tblPhoneCallsFinalIdService()
 {
     Dispose();
 }
}
}
