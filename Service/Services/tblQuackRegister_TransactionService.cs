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
public class tblQuackRegister_TransactionService : ItblQuackRegister_TransactionService
{
private readonly ItblQuackRegister_TransactionRepository _tblQuackRegister_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackRegister_TransactionService(ItblQuackRegister_TransactionRepository objtblQuackRegister_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblQuackRegister_TransactionRepository = objtblQuackRegister_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackRegister_TransactionService Members
public IEnumerable<tblQuackRegister_Transaction> GettblQuackRegister_Transactions()
{
 return _tblQuackRegister_TransactionRepository.GetAll();
}
public IQueryable<tblQuackRegister_Transaction> GettblQuackRegister_Transactions(Expression<Func<tblQuackRegister_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackRegister_TransactionRepository.GetMany(where);
}
public tblQuackRegister_Transaction GettblQuackRegister_TransactionById(int id)
{
 return _tblQuackRegister_TransactionRepository.GetById(id);
}
public void InserttblQuackRegister_Transaction(tblQuackRegister_Transaction objtblQuackRegister_Transaction)
{
_tblQuackRegister_TransactionRepository.Add(objtblQuackRegister_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblQuackRegister_Transaction(IEnumerable<tblQuackRegister_Transaction> objtblQuackRegister_Transaction)
{
foreach (var item in objtblQuackRegister_Transaction)
{
 _tblQuackRegister_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackRegister_Transaction(tblQuackRegister_Transaction objtblQuackRegister_Transaction)
{
   _tblQuackRegister_TransactionRepository.Update(objtblQuackRegister_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblQuackRegister_Transaction(tblQuackRegister_Transaction objtblQuackRegister_Transaction)
{
    _tblQuackRegister_TransactionRepository.Delete(objtblQuackRegister_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackRegister_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackRegister_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackRegister_TransactionRepository != null)
       {
           _tblQuackRegister_TransactionRepository.Dispose();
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
 ~tblQuackRegister_TransactionService()
 {
     Dispose();
 }
}
}
