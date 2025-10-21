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
public class tblLicensingTransactionService : ItblLicensingTransactionService
{
private readonly ItblLicensingTransactionRepository _tblLicensingTransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicensingTransactionService(ItblLicensingTransactionRepository objtblLicensingTransactionRepository, IUnitofWork unitOfWork)
{
 _tblLicensingTransactionRepository = objtblLicensingTransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicensingTransactionService Members
public IEnumerable<tblLicensingTransaction> GettblLicensingTransactions()
{
 return _tblLicensingTransactionRepository.GetAll();
}
public IQueryable<tblLicensingTransaction> GettblLicensingTransactions(Expression<Func<tblLicensingTransaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicensingTransactionRepository.GetMany(where);
}
public tblLicensingTransaction GettblLicensingTransactionById(int id)
{
 return _tblLicensingTransactionRepository.GetById(id);
}
public void InserttblLicensingTransaction(tblLicensingTransaction objtblLicensingTransaction)
{
_tblLicensingTransactionRepository.Add(objtblLicensingTransaction);
_unitOfWork.Commit();
}
public void InsertBulktblLicensingTransaction(IEnumerable<tblLicensingTransaction> objtblLicensingTransaction)
{
foreach (var item in objtblLicensingTransaction)
{
 _tblLicensingTransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicensingTransaction(tblLicensingTransaction objtblLicensingTransaction)
{
   _tblLicensingTransactionRepository.Update(objtblLicensingTransaction);
   _unitOfWork.Commit();
 }
public void DeletetblLicensingTransaction(tblLicensingTransaction objtblLicensingTransaction)
{
    _tblLicensingTransactionRepository.Delete(objtblLicensingTransaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicensingTransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicensingTransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicensingTransactionRepository != null)
       {
           _tblLicensingTransactionRepository.Dispose();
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
 ~tblLicensingTransactionService()
 {
     Dispose();
 }
}
}
