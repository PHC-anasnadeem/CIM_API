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
public class PhcRegistration_Equipment_TransactionService : IPhcRegistration_Equipment_TransactionService
{
private readonly IPhcRegistration_Equipment_TransactionRepository _PhcRegistration_Equipment_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public PhcRegistration_Equipment_TransactionService(IPhcRegistration_Equipment_TransactionRepository objPhcRegistration_Equipment_TransactionRepository, IUnitofWork unitOfWork)
{
 _PhcRegistration_Equipment_TransactionRepository = objPhcRegistration_Equipment_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region IPhcRegistration_Equipment_TransactionService Members
public IEnumerable<PhcRegistration_Equipment_Transaction> GetPhcRegistration_Equipment_Transactions()
{
 return _PhcRegistration_Equipment_TransactionRepository.GetAll();
}
public IQueryable<PhcRegistration_Equipment_Transaction> GetPhcRegistration_Equipment_Transactions(Expression<Func<PhcRegistration_Equipment_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _PhcRegistration_Equipment_TransactionRepository.GetMany(where);
}
public PhcRegistration_Equipment_Transaction GetPhcRegistration_Equipment_TransactionById(int id)
{
 return _PhcRegistration_Equipment_TransactionRepository.GetById(id);
}
public void InsertPhcRegistration_Equipment_Transaction(PhcRegistration_Equipment_Transaction objPhcRegistration_Equipment_Transaction)
{
_PhcRegistration_Equipment_TransactionRepository.Add(objPhcRegistration_Equipment_Transaction);
_unitOfWork.Commit();
}
public void InsertBulkPhcRegistration_Equipment_Transaction(IEnumerable<PhcRegistration_Equipment_Transaction> objPhcRegistration_Equipment_Transaction)
{
foreach (var item in objPhcRegistration_Equipment_Transaction)
{
 _PhcRegistration_Equipment_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePhcRegistration_Equipment_Transaction(PhcRegistration_Equipment_Transaction objPhcRegistration_Equipment_Transaction)
{
   _PhcRegistration_Equipment_TransactionRepository.Update(objPhcRegistration_Equipment_Transaction);
   _unitOfWork.Commit();
 }
public void DeletePhcRegistration_Equipment_Transaction(PhcRegistration_Equipment_Transaction objPhcRegistration_Equipment_Transaction)
{
    _PhcRegistration_Equipment_TransactionRepository.Delete(objPhcRegistration_Equipment_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _PhcRegistration_Equipment_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _PhcRegistration_Equipment_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_PhcRegistration_Equipment_TransactionRepository != null)
       {
           _PhcRegistration_Equipment_TransactionRepository.Dispose();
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
 ~PhcRegistration_Equipment_TransactionService()
 {
     Dispose();
 }
}
}
