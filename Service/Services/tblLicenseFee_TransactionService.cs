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
public class tblLicenseFee_TransactionService : ItblLicenseFee_TransactionService
{
private readonly ItblLicenseFee_TransactionRepository _tblLicenseFee_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicenseFee_TransactionService(ItblLicenseFee_TransactionRepository objtblLicenseFee_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblLicenseFee_TransactionRepository = objtblLicenseFee_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicenseFee_TransactionService Members
public IEnumerable<tblLicenseFee_Transaction> GettblLicenseFee_Transactions()
{
 return _tblLicenseFee_TransactionRepository.GetAll();
}
public IQueryable<tblLicenseFee_Transaction> GettblLicenseFee_Transactions(Expression<Func<tblLicenseFee_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicenseFee_TransactionRepository.GetMany(where);
}
public tblLicenseFee_Transaction GettblLicenseFee_TransactionById(int id)
{
 return _tblLicenseFee_TransactionRepository.GetById(id);
}
public void InserttblLicenseFee_Transaction(tblLicenseFee_Transaction objtblLicenseFee_Transaction)
{
_tblLicenseFee_TransactionRepository.Add(objtblLicenseFee_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblLicenseFee_Transaction(IEnumerable<tblLicenseFee_Transaction> objtblLicenseFee_Transaction)
{
foreach (var item in objtblLicenseFee_Transaction)
{
 _tblLicenseFee_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicenseFee_Transaction(tblLicenseFee_Transaction objtblLicenseFee_Transaction)
{
   _tblLicenseFee_TransactionRepository.Update(objtblLicenseFee_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblLicenseFee_Transaction(tblLicenseFee_Transaction objtblLicenseFee_Transaction)
{
    _tblLicenseFee_TransactionRepository.Delete(objtblLicenseFee_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicenseFee_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicenseFee_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicenseFee_TransactionRepository != null)
       {
           _tblLicenseFee_TransactionRepository.Dispose();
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
 ~tblLicenseFee_TransactionService()
 {
     Dispose();
 }
}
}
