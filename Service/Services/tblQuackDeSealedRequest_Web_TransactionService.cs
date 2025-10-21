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
public class tblQuackDeSealedRequest_Web_TransactionService : ItblQuackDeSealedRequest_Web_TransactionService
{
private readonly ItblQuackDeSealedRequest_Web_TransactionRepository _tblQuackDeSealedRequest_Web_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackDeSealedRequest_Web_TransactionService(ItblQuackDeSealedRequest_Web_TransactionRepository objtblQuackDeSealedRequest_Web_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblQuackDeSealedRequest_Web_TransactionRepository = objtblQuackDeSealedRequest_Web_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackDeSealedRequest_Web_TransactionService Members
public IEnumerable<tblQuackDeSealedRequest_Web_Transaction> GettblQuackDeSealedRequest_Web_Transactions()
{
 return _tblQuackDeSealedRequest_Web_TransactionRepository.GetAll();
}
public IQueryable<tblQuackDeSealedRequest_Web_Transaction> GettblQuackDeSealedRequest_Web_Transactions(Expression<Func<tblQuackDeSealedRequest_Web_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackDeSealedRequest_Web_TransactionRepository.GetMany(where);
}
public tblQuackDeSealedRequest_Web_Transaction GettblQuackDeSealedRequest_Web_TransactionById(int id)
{
 return _tblQuackDeSealedRequest_Web_TransactionRepository.GetById(id);
}
public void InserttblQuackDeSealedRequest_Web_Transaction(tblQuackDeSealedRequest_Web_Transaction objtblQuackDeSealedRequest_Web_Transaction)
{
_tblQuackDeSealedRequest_Web_TransactionRepository.Add(objtblQuackDeSealedRequest_Web_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblQuackDeSealedRequest_Web_Transaction(IEnumerable<tblQuackDeSealedRequest_Web_Transaction> objtblQuackDeSealedRequest_Web_Transaction)
{
foreach (var item in objtblQuackDeSealedRequest_Web_Transaction)
{
 _tblQuackDeSealedRequest_Web_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackDeSealedRequest_Web_Transaction(tblQuackDeSealedRequest_Web_Transaction objtblQuackDeSealedRequest_Web_Transaction)
{
   _tblQuackDeSealedRequest_Web_TransactionRepository.Update(objtblQuackDeSealedRequest_Web_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblQuackDeSealedRequest_Web_Transaction(tblQuackDeSealedRequest_Web_Transaction objtblQuackDeSealedRequest_Web_Transaction)
{
    _tblQuackDeSealedRequest_Web_TransactionRepository.Delete(objtblQuackDeSealedRequest_Web_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackDeSealedRequest_Web_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackDeSealedRequest_Web_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackDeSealedRequest_Web_TransactionRepository != null)
       {
           _tblQuackDeSealedRequest_Web_TransactionRepository.Dispose();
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
 ~tblQuackDeSealedRequest_Web_TransactionService()
 {
     Dispose();
 }
}
}
