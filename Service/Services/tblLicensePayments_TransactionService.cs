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
public class tblLicensePayments_TransactionService : ItblLicensePayments_TransactionService
{
private readonly ItblLicensePayments_TransactionRepository _tblLicensePayments_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicensePayments_TransactionService(ItblLicensePayments_TransactionRepository objtblLicensePayments_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblLicensePayments_TransactionRepository = objtblLicensePayments_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicensePayments_TransactionService Members
public IEnumerable<tblLicensePayments_Transaction> GettblLicensePayments_Transactions()
{
 return _tblLicensePayments_TransactionRepository.GetAll();
}
public IQueryable<tblLicensePayments_Transaction> GettblLicensePayments_Transactions(Expression<Func<tblLicensePayments_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicensePayments_TransactionRepository.GetMany(where);
}
public tblLicensePayments_Transaction GettblLicensePayments_TransactionById(int id)
{
 return _tblLicensePayments_TransactionRepository.GetById(id);
}
public void InserttblLicensePayments_Transaction(tblLicensePayments_Transaction objtblLicensePayments_Transaction)
{
_tblLicensePayments_TransactionRepository.Add(objtblLicensePayments_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblLicensePayments_Transaction(IEnumerable<tblLicensePayments_Transaction> objtblLicensePayments_Transaction)
{
foreach (var item in objtblLicensePayments_Transaction)
{
 _tblLicensePayments_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicensePayments_Transaction(tblLicensePayments_Transaction objtblLicensePayments_Transaction)
{
   _tblLicensePayments_TransactionRepository.Update(objtblLicensePayments_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblLicensePayments_Transaction(tblLicensePayments_Transaction objtblLicensePayments_Transaction)
{
    _tblLicensePayments_TransactionRepository.Delete(objtblLicensePayments_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicensePayments_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicensePayments_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicensePayments_TransactionRepository != null)
       {
           _tblLicensePayments_TransactionRepository.Dispose();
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
 ~tblLicensePayments_TransactionService()
 {
     Dispose();
 }
}
}
