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
public class tblQuackSealedRegisterTotalService : ItblQuackSealedRegisterTotalService
{
private readonly ItblQuackSealedRegisterTotalRepository _tblQuackSealedRegisterTotalRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackSealedRegisterTotalService(ItblQuackSealedRegisterTotalRepository objtblQuackSealedRegisterTotalRepository, IUnitofWork unitOfWork)
{
 _tblQuackSealedRegisterTotalRepository = objtblQuackSealedRegisterTotalRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackSealedRegisterTotalService Members
public IEnumerable<tblQuackSealedRegisterTotal> GettblQuackSealedRegisterTotals()
{
 return _tblQuackSealedRegisterTotalRepository.GetAll();
}
public IQueryable<tblQuackSealedRegisterTotal> GettblQuackSealedRegisterTotals(Expression<Func<tblQuackSealedRegisterTotal, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackSealedRegisterTotalRepository.GetMany(where);
}
public tblQuackSealedRegisterTotal GettblQuackSealedRegisterTotalById(int id)
{
 return _tblQuackSealedRegisterTotalRepository.GetById(id);
}
public void InserttblQuackSealedRegisterTotal(tblQuackSealedRegisterTotal objtblQuackSealedRegisterTotal)
{
_tblQuackSealedRegisterTotalRepository.Add(objtblQuackSealedRegisterTotal);
_unitOfWork.Commit();
}
public void InsertBulktblQuackSealedRegisterTotal(IEnumerable<tblQuackSealedRegisterTotal> objtblQuackSealedRegisterTotal)
{
foreach (var item in objtblQuackSealedRegisterTotal)
{
 _tblQuackSealedRegisterTotalRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackSealedRegisterTotal(tblQuackSealedRegisterTotal objtblQuackSealedRegisterTotal)
{
   _tblQuackSealedRegisterTotalRepository.Update(objtblQuackSealedRegisterTotal);
   _unitOfWork.Commit();
 }
public void DeletetblQuackSealedRegisterTotal(tblQuackSealedRegisterTotal objtblQuackSealedRegisterTotal)
{
    _tblQuackSealedRegisterTotalRepository.Delete(objtblQuackSealedRegisterTotal);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackSealedRegisterTotalRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackSealedRegisterTotalRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackSealedRegisterTotalRepository != null)
       {
           _tblQuackSealedRegisterTotalRepository.Dispose();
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
 ~tblQuackSealedRegisterTotalService()
 {
     Dispose();
 }
}
}
