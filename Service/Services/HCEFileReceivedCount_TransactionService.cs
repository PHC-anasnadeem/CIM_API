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
public class HCEFileReceivedCount_TransactionService : IHCEFileReceivedCount_TransactionService
{
private readonly IHCEFileReceivedCount_TransactionRepository _HCEFileReceivedCount_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public HCEFileReceivedCount_TransactionService(IHCEFileReceivedCount_TransactionRepository objHCEFileReceivedCount_TransactionRepository, IUnitofWork unitOfWork)
{
 _HCEFileReceivedCount_TransactionRepository = objHCEFileReceivedCount_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region IHCEFileReceivedCount_TransactionService Members
public IEnumerable<HCEFileReceivedCount_Transaction> GetHCEFileReceivedCount_Transactions()
{
 return _HCEFileReceivedCount_TransactionRepository.GetAll();
}
public IQueryable<HCEFileReceivedCount_Transaction> GetHCEFileReceivedCount_Transactions(Expression<Func<HCEFileReceivedCount_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _HCEFileReceivedCount_TransactionRepository.GetMany(where);
}
public HCEFileReceivedCount_Transaction GetHCEFileReceivedCount_TransactionById(int id)
{
 return _HCEFileReceivedCount_TransactionRepository.GetById(id);
}
public void InsertHCEFileReceivedCount_Transaction(HCEFileReceivedCount_Transaction objHCEFileReceivedCount_Transaction)
{
_HCEFileReceivedCount_TransactionRepository.Add(objHCEFileReceivedCount_Transaction);
_unitOfWork.Commit();
}
public void InsertBulkHCEFileReceivedCount_Transaction(IEnumerable<HCEFileReceivedCount_Transaction> objHCEFileReceivedCount_Transaction)
{
foreach (var item in objHCEFileReceivedCount_Transaction)
{
 _HCEFileReceivedCount_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateHCEFileReceivedCount_Transaction(HCEFileReceivedCount_Transaction objHCEFileReceivedCount_Transaction)
{
   _HCEFileReceivedCount_TransactionRepository.Update(objHCEFileReceivedCount_Transaction);
   _unitOfWork.Commit();
 }
public void DeleteHCEFileReceivedCount_Transaction(HCEFileReceivedCount_Transaction objHCEFileReceivedCount_Transaction)
{
    _HCEFileReceivedCount_TransactionRepository.Delete(objHCEFileReceivedCount_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _HCEFileReceivedCount_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _HCEFileReceivedCount_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_HCEFileReceivedCount_TransactionRepository != null)
       {
           _HCEFileReceivedCount_TransactionRepository.Dispose();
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
 ~HCEFileReceivedCount_TransactionService()
 {
     Dispose();
 }
}
}
