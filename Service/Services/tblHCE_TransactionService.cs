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
public class tblHCE_TransactionService : ItblHCE_TransactionService
{
private readonly ItblHCE_TransactionRepository _tblHCE_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCE_TransactionService(ItblHCE_TransactionRepository objtblHCE_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHCE_TransactionRepository = objtblHCE_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCE_TransactionService Members
public IEnumerable<tblHCE_Transaction> GettblHCE_Transactions()
{
 return _tblHCE_TransactionRepository.GetAll();
}
public IQueryable<tblHCE_Transaction> GettblHCE_Transactions(Expression<Func<tblHCE_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCE_TransactionRepository.GetMany(where);
}
public tblHCE_Transaction GettblHCE_TransactionById(int id)
{
 return _tblHCE_TransactionRepository.GetById(id);
}
public void InserttblHCE_Transaction(tblHCE_Transaction objtblHCE_Transaction)
{
_tblHCE_TransactionRepository.Add(objtblHCE_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHCE_Transaction(IEnumerable<tblHCE_Transaction> objtblHCE_Transaction)
{
foreach (var item in objtblHCE_Transaction)
{
 _tblHCE_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCE_Transaction(tblHCE_Transaction objtblHCE_Transaction)
{
   _tblHCE_TransactionRepository.Update(objtblHCE_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHCE_Transaction(tblHCE_Transaction objtblHCE_Transaction)
{
    _tblHCE_TransactionRepository.Delete(objtblHCE_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCE_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCE_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCE_TransactionRepository != null)
       {
           _tblHCE_TransactionRepository.Dispose();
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
 ~tblHCE_TransactionService()
 {
     Dispose();
 }
}
}
