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
public class tblHcsp_RegularAssessment_TransactionService : ItblHcsp_RegularAssessment_TransactionService
{
private readonly ItblHcsp_RegularAssessment_TransactionRepository _tblHcsp_RegularAssessment_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_RegularAssessment_TransactionService(ItblHcsp_RegularAssessment_TransactionRepository objtblHcsp_RegularAssessment_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_RegularAssessment_TransactionRepository = objtblHcsp_RegularAssessment_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_RegularAssessment_TransactionService Members
public IEnumerable<tblHcsp_RegularAssessment_Transaction> GettblHcsp_RegularAssessment_Transactions()
{
 return _tblHcsp_RegularAssessment_TransactionRepository.GetAll();
}
public IQueryable<tblHcsp_RegularAssessment_Transaction> GettblHcsp_RegularAssessment_Transactions(Expression<Func<tblHcsp_RegularAssessment_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_RegularAssessment_TransactionRepository.GetMany(where);
}
public tblHcsp_RegularAssessment_Transaction GettblHcsp_RegularAssessment_TransactionById(int id)
{
 return _tblHcsp_RegularAssessment_TransactionRepository.GetById(id);
}
public void InserttblHcsp_RegularAssessment_Transaction(tblHcsp_RegularAssessment_Transaction objtblHcsp_RegularAssessment_Transaction)
{
_tblHcsp_RegularAssessment_TransactionRepository.Add(objtblHcsp_RegularAssessment_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_RegularAssessment_Transaction(IEnumerable<tblHcsp_RegularAssessment_Transaction> objtblHcsp_RegularAssessment_Transaction)
{
foreach (var item in objtblHcsp_RegularAssessment_Transaction)
{
 _tblHcsp_RegularAssessment_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_RegularAssessment_Transaction(tblHcsp_RegularAssessment_Transaction objtblHcsp_RegularAssessment_Transaction)
{
   _tblHcsp_RegularAssessment_TransactionRepository.Update(objtblHcsp_RegularAssessment_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_RegularAssessment_Transaction(tblHcsp_RegularAssessment_Transaction objtblHcsp_RegularAssessment_Transaction)
{
    _tblHcsp_RegularAssessment_TransactionRepository.Delete(objtblHcsp_RegularAssessment_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_RegularAssessment_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_RegularAssessment_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_RegularAssessment_TransactionRepository != null)
       {
           _tblHcsp_RegularAssessment_TransactionRepository.Dispose();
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
 ~tblHcsp_RegularAssessment_TransactionService()
 {
     Dispose();
 }
}
}
