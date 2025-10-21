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
public class tblComplaint_Nature_of_Harm_Done_Detail_TransactionService : ItblComplaint_Nature_of_Harm_Done_Detail_TransactionService
{
private readonly ItblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_Nature_of_Harm_Done_Detail_TransactionService(ItblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository objtblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository = objtblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_Nature_of_Harm_Done_Detail_TransactionService Members
public IEnumerable<tblComplaint_Nature_of_Harm_Done_Detail_Transaction> GettblComplaint_Nature_of_Harm_Done_Detail_Transactions()
{
 return _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.GetAll();
}
public IQueryable<tblComplaint_Nature_of_Harm_Done_Detail_Transaction> GettblComplaint_Nature_of_Harm_Done_Detail_Transactions(Expression<Func<tblComplaint_Nature_of_Harm_Done_Detail_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.GetMany(where);
}
public tblComplaint_Nature_of_Harm_Done_Detail_Transaction GettblComplaint_Nature_of_Harm_Done_Detail_TransactionById(int id)
{
 return _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.GetById(id);
}
public void InserttblComplaint_Nature_of_Harm_Done_Detail_Transaction(tblComplaint_Nature_of_Harm_Done_Detail_Transaction objtblComplaint_Nature_of_Harm_Done_Detail_Transaction)
{
_tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.Add(objtblComplaint_Nature_of_Harm_Done_Detail_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_Nature_of_Harm_Done_Detail_Transaction(IEnumerable<tblComplaint_Nature_of_Harm_Done_Detail_Transaction> objtblComplaint_Nature_of_Harm_Done_Detail_Transaction)
{
foreach (var item in objtblComplaint_Nature_of_Harm_Done_Detail_Transaction)
{
 _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_Nature_of_Harm_Done_Detail_Transaction(tblComplaint_Nature_of_Harm_Done_Detail_Transaction objtblComplaint_Nature_of_Harm_Done_Detail_Transaction)
{
   _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.Update(objtblComplaint_Nature_of_Harm_Done_Detail_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_Nature_of_Harm_Done_Detail_Transaction(tblComplaint_Nature_of_Harm_Done_Detail_Transaction objtblComplaint_Nature_of_Harm_Done_Detail_Transaction)
{
    _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.Delete(objtblComplaint_Nature_of_Harm_Done_Detail_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository != null)
       {
           _tblComplaint_Nature_of_Harm_Done_Detail_TransactionRepository.Dispose();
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
 ~tblComplaint_Nature_of_Harm_Done_Detail_TransactionService()
 {
     Dispose();
 }
}
}
