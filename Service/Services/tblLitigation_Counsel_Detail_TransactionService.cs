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
public class tblLitigation_Counsel_Detail_TransactionService : ItblLitigation_Counsel_Detail_TransactionService
{
private readonly ItblLitigation_Counsel_Detail_TransactionRepository _tblLitigation_Counsel_Detail_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLitigation_Counsel_Detail_TransactionService(ItblLitigation_Counsel_Detail_TransactionRepository objtblLitigation_Counsel_Detail_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblLitigation_Counsel_Detail_TransactionRepository = objtblLitigation_Counsel_Detail_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLitigation_Counsel_Detail_TransactionService Members
public IEnumerable<tblLitigation_Counsel_Detail_Transaction> GettblLitigation_Counsel_Detail_Transactions()
{
 return _tblLitigation_Counsel_Detail_TransactionRepository.GetAll();
}
public IQueryable<tblLitigation_Counsel_Detail_Transaction> GettblLitigation_Counsel_Detail_Transactions(Expression<Func<tblLitigation_Counsel_Detail_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLitigation_Counsel_Detail_TransactionRepository.GetMany(where);
}
public tblLitigation_Counsel_Detail_Transaction GettblLitigation_Counsel_Detail_TransactionById(int id)
{
 return _tblLitigation_Counsel_Detail_TransactionRepository.GetById(id);
}
public void InserttblLitigation_Counsel_Detail_Transaction(tblLitigation_Counsel_Detail_Transaction objtblLitigation_Counsel_Detail_Transaction)
{
_tblLitigation_Counsel_Detail_TransactionRepository.Add(objtblLitigation_Counsel_Detail_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblLitigation_Counsel_Detail_Transaction(IEnumerable<tblLitigation_Counsel_Detail_Transaction> objtblLitigation_Counsel_Detail_Transaction)
{
foreach (var item in objtblLitigation_Counsel_Detail_Transaction)
{
 _tblLitigation_Counsel_Detail_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLitigation_Counsel_Detail_Transaction(tblLitigation_Counsel_Detail_Transaction objtblLitigation_Counsel_Detail_Transaction)
{
   _tblLitigation_Counsel_Detail_TransactionRepository.Update(objtblLitigation_Counsel_Detail_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblLitigation_Counsel_Detail_Transaction(tblLitigation_Counsel_Detail_Transaction objtblLitigation_Counsel_Detail_Transaction)
{
    _tblLitigation_Counsel_Detail_TransactionRepository.Delete(objtblLitigation_Counsel_Detail_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLitigation_Counsel_Detail_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLitigation_Counsel_Detail_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLitigation_Counsel_Detail_TransactionRepository != null)
       {
           _tblLitigation_Counsel_Detail_TransactionRepository.Dispose();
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
 ~tblLitigation_Counsel_Detail_TransactionService()
 {
     Dispose();
 }
}
}
