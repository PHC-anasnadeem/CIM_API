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
public class tblLegalCaseDisposalMethodService : ItblLegalCaseDisposalMethodService
{
private readonly ItblLegalCaseDisposalMethodRepository _tblLegalCaseDisposalMethodRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegalCaseDisposalMethodService(ItblLegalCaseDisposalMethodRepository objtblLegalCaseDisposalMethodRepository, IUnitofWork unitOfWork)
{
 _tblLegalCaseDisposalMethodRepository = objtblLegalCaseDisposalMethodRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegalCaseDisposalMethodService Members
public IEnumerable<tblLegalCaseDisposalMethod> GettblLegalCaseDisposalMethods()
{
 return _tblLegalCaseDisposalMethodRepository.GetAll();
}
public IQueryable<tblLegalCaseDisposalMethod> GettblLegalCaseDisposalMethods(Expression<Func<tblLegalCaseDisposalMethod, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegalCaseDisposalMethodRepository.GetMany(where);
}
public tblLegalCaseDisposalMethod GettblLegalCaseDisposalMethodById(int id)
{
 return _tblLegalCaseDisposalMethodRepository.GetById(id);
}
public void InserttblLegalCaseDisposalMethod(tblLegalCaseDisposalMethod objtblLegalCaseDisposalMethod)
{
_tblLegalCaseDisposalMethodRepository.Add(objtblLegalCaseDisposalMethod);
_unitOfWork.Commit();
}
public void InsertBulktblLegalCaseDisposalMethod(IEnumerable<tblLegalCaseDisposalMethod> objtblLegalCaseDisposalMethod)
{
foreach (var item in objtblLegalCaseDisposalMethod)
{
 _tblLegalCaseDisposalMethodRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegalCaseDisposalMethod(tblLegalCaseDisposalMethod objtblLegalCaseDisposalMethod)
{
   _tblLegalCaseDisposalMethodRepository.Update(objtblLegalCaseDisposalMethod);
   _unitOfWork.Commit();
 }
public void DeletetblLegalCaseDisposalMethod(tblLegalCaseDisposalMethod objtblLegalCaseDisposalMethod)
{
    _tblLegalCaseDisposalMethodRepository.Delete(objtblLegalCaseDisposalMethod);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegalCaseDisposalMethodRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegalCaseDisposalMethodRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegalCaseDisposalMethodRepository != null)
       {
           _tblLegalCaseDisposalMethodRepository.Dispose();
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
 ~tblLegalCaseDisposalMethodService()
 {
     Dispose();
 }
}
}
