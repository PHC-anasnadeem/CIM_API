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
public class tblContactService : ItblContactService
{
private readonly ItblContactRepository _tblContactRepository;
private readonly IUnitofWork _unitOfWork;
public tblContactService(ItblContactRepository objtblContactRepository, IUnitofWork unitOfWork)
{
 _tblContactRepository = objtblContactRepository;
 _unitOfWork = unitOfWork;
}
#region ItblContactService Members
public IEnumerable<tblContact> GettblContacts()
{
 return _tblContactRepository.GetAll();
}
public IQueryable<tblContact> GettblContacts(Expression<Func<tblContact, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblContactRepository.GetMany(where);
}
public tblContact GettblContactById(int id)
{
 return _tblContactRepository.GetById(id);
}
public void InserttblContact(tblContact objtblContact)
{
_tblContactRepository.Add(objtblContact);
_unitOfWork.Commit();
}
public void InsertBulktblContact(IEnumerable<tblContact> objtblContact)
{
foreach (var item in objtblContact)
{
 _tblContactRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblContact(tblContact objtblContact)
{
   _tblContactRepository.Update(objtblContact);
   _unitOfWork.Commit();
 }
public void DeletetblContact(tblContact objtblContact)
{
    _tblContactRepository.Delete(objtblContact);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblContactRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblContactRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblContactRepository != null)
       {
           _tblContactRepository.Dispose();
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
 ~tblContactService()
 {
     Dispose();
 }
}
}
