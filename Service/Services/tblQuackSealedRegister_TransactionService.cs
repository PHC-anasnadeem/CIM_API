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
public class tblQuackSealedRegister_TransactionService : ItblQuackSealedRegister_TransactionService
{
private readonly ItblQuackSealedRegister_TransactionRepository _tblQuackSealedRegister_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackSealedRegister_TransactionService(ItblQuackSealedRegister_TransactionRepository objtblQuackSealedRegister_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblQuackSealedRegister_TransactionRepository = objtblQuackSealedRegister_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackSealedRegister_TransactionService Members
public IEnumerable<tblQuackSealedRegister_Transaction> GettblQuackSealedRegister_Transactions()
{
 return _tblQuackSealedRegister_TransactionRepository.GetAll();
}
public IQueryable<tblQuackSealedRegister_Transaction> GettblQuackSealedRegister_Transactions(Expression<Func<tblQuackSealedRegister_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackSealedRegister_TransactionRepository.GetMany(where);
}
public tblQuackSealedRegister_Transaction GettblQuackSealedRegister_TransactionById(int id)
{
 return _tblQuackSealedRegister_TransactionRepository.GetById(id);
}
public void InserttblQuackSealedRegister_Transaction(tblQuackSealedRegister_Transaction objtblQuackSealedRegister_Transaction)
{
_tblQuackSealedRegister_TransactionRepository.Add(objtblQuackSealedRegister_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblQuackSealedRegister_Transaction(IEnumerable<tblQuackSealedRegister_Transaction> objtblQuackSealedRegister_Transaction)
{
foreach (var item in objtblQuackSealedRegister_Transaction)
{
 _tblQuackSealedRegister_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackSealedRegister_Transaction(tblQuackSealedRegister_Transaction objtblQuackSealedRegister_Transaction)
{
   _tblQuackSealedRegister_TransactionRepository.Update(objtblQuackSealedRegister_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblQuackSealedRegister_Transaction(tblQuackSealedRegister_Transaction objtblQuackSealedRegister_Transaction)
{
    _tblQuackSealedRegister_TransactionRepository.Delete(objtblQuackSealedRegister_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackSealedRegister_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackSealedRegister_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackSealedRegister_TransactionRepository != null)
       {
           _tblQuackSealedRegister_TransactionRepository.Dispose();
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
 ~tblQuackSealedRegister_TransactionService()
 {
     Dispose();
 }
}
}
