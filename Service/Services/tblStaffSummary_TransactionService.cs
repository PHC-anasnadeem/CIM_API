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
public class tblStaffSummary_TransactionService : ItblStaffSummary_TransactionService
{
private readonly ItblStaffSummary_TransactionRepository _tblStaffSummary_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblStaffSummary_TransactionService(ItblStaffSummary_TransactionRepository objtblStaffSummary_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblStaffSummary_TransactionRepository = objtblStaffSummary_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStaffSummary_TransactionService Members
public IEnumerable<tblStaffSummary_Transaction> GettblStaffSummary_Transactions()
{
 return _tblStaffSummary_TransactionRepository.GetAll();
}
public IQueryable<tblStaffSummary_Transaction> GettblStaffSummary_Transactions(Expression<Func<tblStaffSummary_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStaffSummary_TransactionRepository.GetMany(where);
}
public tblStaffSummary_Transaction GettblStaffSummary_TransactionById(int id)
{
 return _tblStaffSummary_TransactionRepository.GetById(id);
}
public void InserttblStaffSummary_Transaction(tblStaffSummary_Transaction objtblStaffSummary_Transaction)
{
_tblStaffSummary_TransactionRepository.Add(objtblStaffSummary_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblStaffSummary_Transaction(IEnumerable<tblStaffSummary_Transaction> objtblStaffSummary_Transaction)
{
foreach (var item in objtblStaffSummary_Transaction)
{
 _tblStaffSummary_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStaffSummary_Transaction(tblStaffSummary_Transaction objtblStaffSummary_Transaction)
{
   _tblStaffSummary_TransactionRepository.Update(objtblStaffSummary_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblStaffSummary_Transaction(tblStaffSummary_Transaction objtblStaffSummary_Transaction)
{
    _tblStaffSummary_TransactionRepository.Delete(objtblStaffSummary_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStaffSummary_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStaffSummary_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStaffSummary_TransactionRepository != null)
       {
           _tblStaffSummary_TransactionRepository.Dispose();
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
 ~tblStaffSummary_TransactionService()
 {
     Dispose();
 }
}
}
