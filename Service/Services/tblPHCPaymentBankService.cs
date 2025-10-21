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
public class tblPHCPaymentBankService : ItblPHCPaymentBankService
{
private readonly ItblPHCPaymentBankRepository _tblPHCPaymentBankRepository;
private readonly IUnitofWork _unitOfWork;
public tblPHCPaymentBankService(ItblPHCPaymentBankRepository objtblPHCPaymentBankRepository, IUnitofWork unitOfWork)
{
 _tblPHCPaymentBankRepository = objtblPHCPaymentBankRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPHCPaymentBankService Members
public IEnumerable<tblPHCPaymentBank> GettblPHCPaymentBanks()
{
 return _tblPHCPaymentBankRepository.GetAll();
}
public IQueryable<tblPHCPaymentBank> GettblPHCPaymentBanks(Expression<Func<tblPHCPaymentBank, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPHCPaymentBankRepository.GetMany(where);
}
public tblPHCPaymentBank GettblPHCPaymentBankById(int id)
{
 return _tblPHCPaymentBankRepository.GetById(id);
}
public void InserttblPHCPaymentBank(tblPHCPaymentBank objtblPHCPaymentBank)
{
_tblPHCPaymentBankRepository.Add(objtblPHCPaymentBank);
_unitOfWork.Commit();
}
public void InsertBulktblPHCPaymentBank(IEnumerable<tblPHCPaymentBank> objtblPHCPaymentBank)
{
foreach (var item in objtblPHCPaymentBank)
{
 _tblPHCPaymentBankRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPHCPaymentBank(tblPHCPaymentBank objtblPHCPaymentBank)
{
   _tblPHCPaymentBankRepository.Update(objtblPHCPaymentBank);
   _unitOfWork.Commit();
 }
public void DeletetblPHCPaymentBank(tblPHCPaymentBank objtblPHCPaymentBank)
{
    _tblPHCPaymentBankRepository.Delete(objtblPHCPaymentBank);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPHCPaymentBankRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPHCPaymentBankRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPHCPaymentBankRepository != null)
       {
           _tblPHCPaymentBankRepository.Dispose();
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
 ~tblPHCPaymentBankService()
 {
     Dispose();
 }
}
}
