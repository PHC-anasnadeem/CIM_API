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
public class tblHcsp_Training_TransactionService : ItblHcsp_Training_TransactionService
{
private readonly ItblHcsp_Training_TransactionRepository _tblHcsp_Training_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_Training_TransactionService(ItblHcsp_Training_TransactionRepository objtblHcsp_Training_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_Training_TransactionRepository = objtblHcsp_Training_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_Training_TransactionService Members
public IEnumerable<tblHcsp_Training_Transaction> GettblHcsp_Training_Transactions()
{
 return _tblHcsp_Training_TransactionRepository.GetAll();
}
public IQueryable<tblHcsp_Training_Transaction> GettblHcsp_Training_Transactions(Expression<Func<tblHcsp_Training_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_Training_TransactionRepository.GetMany(where);
}
public tblHcsp_Training_Transaction GettblHcsp_Training_TransactionById(int id)
{
 return _tblHcsp_Training_TransactionRepository.GetById(id);
}
public void InserttblHcsp_Training_Transaction(tblHcsp_Training_Transaction objtblHcsp_Training_Transaction)
{
_tblHcsp_Training_TransactionRepository.Add(objtblHcsp_Training_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_Training_Transaction(IEnumerable<tblHcsp_Training_Transaction> objtblHcsp_Training_Transaction)
{
foreach (var item in objtblHcsp_Training_Transaction)
{
 _tblHcsp_Training_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_Training_Transaction(tblHcsp_Training_Transaction objtblHcsp_Training_Transaction)
{
   _tblHcsp_Training_TransactionRepository.Update(objtblHcsp_Training_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_Training_Transaction(tblHcsp_Training_Transaction objtblHcsp_Training_Transaction)
{
    _tblHcsp_Training_TransactionRepository.Delete(objtblHcsp_Training_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_Training_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_Training_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_Training_TransactionRepository != null)
       {
           _tblHcsp_Training_TransactionRepository.Dispose();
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
 ~tblHcsp_Training_TransactionService()
 {
     Dispose();
 }
}
}
