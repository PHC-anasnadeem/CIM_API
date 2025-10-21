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
public class tblHCERegistration_TransactionService : ItblHCERegistration_TransactionService
{
private readonly ItblHCERegistration_TransactionRepository _tblHCERegistration_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCERegistration_TransactionService(ItblHCERegistration_TransactionRepository objtblHCERegistration_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHCERegistration_TransactionRepository = objtblHCERegistration_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCERegistration_TransactionService Members
public IEnumerable<tblHCERegistration_Transaction> GettblHCERegistration_Transactions()
{
 return _tblHCERegistration_TransactionRepository.GetAll();
}
public IQueryable<tblHCERegistration_Transaction> GettblHCERegistration_Transactions(Expression<Func<tblHCERegistration_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCERegistration_TransactionRepository.GetMany(where);
}
public tblHCERegistration_Transaction GettblHCERegistration_TransactionById(int id)
{
 return _tblHCERegistration_TransactionRepository.GetById(id);
}
public void InserttblHCERegistration_Transaction(tblHCERegistration_Transaction objtblHCERegistration_Transaction)
{
_tblHCERegistration_TransactionRepository.Add(objtblHCERegistration_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHCERegistration_Transaction(IEnumerable<tblHCERegistration_Transaction> objtblHCERegistration_Transaction)
{
foreach (var item in objtblHCERegistration_Transaction)
{
 _tblHCERegistration_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCERegistration_Transaction(tblHCERegistration_Transaction objtblHCERegistration_Transaction)
{
   _tblHCERegistration_TransactionRepository.Update(objtblHCERegistration_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHCERegistration_Transaction(tblHCERegistration_Transaction objtblHCERegistration_Transaction)
{
    _tblHCERegistration_TransactionRepository.Delete(objtblHCERegistration_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCERegistration_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCERegistration_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCERegistration_TransactionRepository != null)
       {
           _tblHCERegistration_TransactionRepository.Dispose();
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
 ~tblHCERegistration_TransactionService()
 {
     Dispose();
 }
}
}
