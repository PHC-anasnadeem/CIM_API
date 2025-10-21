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
public class tblPhcRegistration_Machinery_TransactionService : ItblPhcRegistration_Machinery_TransactionService
{
private readonly ItblPhcRegistration_Machinery_TransactionRepository _tblPhcRegistration_Machinery_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblPhcRegistration_Machinery_TransactionService(ItblPhcRegistration_Machinery_TransactionRepository objtblPhcRegistration_Machinery_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblPhcRegistration_Machinery_TransactionRepository = objtblPhcRegistration_Machinery_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPhcRegistration_Machinery_TransactionService Members
public IEnumerable<tblPhcRegistration_Machinery_Transaction> GettblPhcRegistration_Machinery_Transactions()
{
 return _tblPhcRegistration_Machinery_TransactionRepository.GetAll();
}
public IQueryable<tblPhcRegistration_Machinery_Transaction> GettblPhcRegistration_Machinery_Transactions(Expression<Func<tblPhcRegistration_Machinery_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPhcRegistration_Machinery_TransactionRepository.GetMany(where);
}
public tblPhcRegistration_Machinery_Transaction GettblPhcRegistration_Machinery_TransactionById(int id)
{
 return _tblPhcRegistration_Machinery_TransactionRepository.GetById(id);
}
public void InserttblPhcRegistration_Machinery_Transaction(tblPhcRegistration_Machinery_Transaction objtblPhcRegistration_Machinery_Transaction)
{
_tblPhcRegistration_Machinery_TransactionRepository.Add(objtblPhcRegistration_Machinery_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblPhcRegistration_Machinery_Transaction(IEnumerable<tblPhcRegistration_Machinery_Transaction> objtblPhcRegistration_Machinery_Transaction)
{
foreach (var item in objtblPhcRegistration_Machinery_Transaction)
{
 _tblPhcRegistration_Machinery_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPhcRegistration_Machinery_Transaction(tblPhcRegistration_Machinery_Transaction objtblPhcRegistration_Machinery_Transaction)
{
   _tblPhcRegistration_Machinery_TransactionRepository.Update(objtblPhcRegistration_Machinery_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblPhcRegistration_Machinery_Transaction(tblPhcRegistration_Machinery_Transaction objtblPhcRegistration_Machinery_Transaction)
{
    _tblPhcRegistration_Machinery_TransactionRepository.Delete(objtblPhcRegistration_Machinery_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPhcRegistration_Machinery_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPhcRegistration_Machinery_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPhcRegistration_Machinery_TransactionRepository != null)
       {
           _tblPhcRegistration_Machinery_TransactionRepository.Dispose();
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
 ~tblPhcRegistration_Machinery_TransactionService()
 {
     Dispose();
 }
}
}
