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
public class tblHCSP_Database_TransactionService : ItblHCSP_Database_TransactionService
{
private readonly ItblHCSP_Database_TransactionRepository _tblHCSP_Database_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_Database_TransactionService(ItblHCSP_Database_TransactionRepository objtblHCSP_Database_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHCSP_Database_TransactionRepository = objtblHCSP_Database_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_Database_TransactionService Members
public IEnumerable<tblHCSP_Database_Transaction> GettblHCSP_Database_Transactions()
{
 return _tblHCSP_Database_TransactionRepository.GetAll();
}
public IQueryable<tblHCSP_Database_Transaction> GettblHCSP_Database_Transactions(Expression<Func<tblHCSP_Database_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_Database_TransactionRepository.GetMany(where);
}
public tblHCSP_Database_Transaction GettblHCSP_Database_TransactionById(int id)
{
 return _tblHCSP_Database_TransactionRepository.GetById(id);
}
public void InserttblHCSP_Database_Transaction(tblHCSP_Database_Transaction objtblHCSP_Database_Transaction)
{
_tblHCSP_Database_TransactionRepository.Add(objtblHCSP_Database_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_Database_Transaction(IEnumerable<tblHCSP_Database_Transaction> objtblHCSP_Database_Transaction)
{
foreach (var item in objtblHCSP_Database_Transaction)
{
 _tblHCSP_Database_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_Database_Transaction(tblHCSP_Database_Transaction objtblHCSP_Database_Transaction)
{
   _tblHCSP_Database_TransactionRepository.Update(objtblHCSP_Database_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_Database_Transaction(tblHCSP_Database_Transaction objtblHCSP_Database_Transaction)
{
    _tblHCSP_Database_TransactionRepository.Delete(objtblHCSP_Database_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_Database_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_Database_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_Database_TransactionRepository != null)
       {
           _tblHCSP_Database_TransactionRepository.Dispose();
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
 ~tblHCSP_Database_TransactionService()
 {
     Dispose();
 }
}
}
