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
public class tblLegalInterimReliefService : ItblLegalInterimReliefService
{
private readonly ItblLegalInterimReliefRepository _tblLegalInterimReliefRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegalInterimReliefService(ItblLegalInterimReliefRepository objtblLegalInterimReliefRepository, IUnitofWork unitOfWork)
{
 _tblLegalInterimReliefRepository = objtblLegalInterimReliefRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegalInterimReliefService Members
public IEnumerable<tblLegalInterimRelief> GettblLegalInterimReliefs()
{
 return _tblLegalInterimReliefRepository.GetAll();
}
public IQueryable<tblLegalInterimRelief> GettblLegalInterimReliefs(Expression<Func<tblLegalInterimRelief, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegalInterimReliefRepository.GetMany(where);
}
public tblLegalInterimRelief GettblLegalInterimReliefById(int id)
{
 return _tblLegalInterimReliefRepository.GetById(id);
}
public void InserttblLegalInterimRelief(tblLegalInterimRelief objtblLegalInterimRelief)
{
_tblLegalInterimReliefRepository.Add(objtblLegalInterimRelief);
_unitOfWork.Commit();
}
public void InsertBulktblLegalInterimRelief(IEnumerable<tblLegalInterimRelief> objtblLegalInterimRelief)
{
foreach (var item in objtblLegalInterimRelief)
{
 _tblLegalInterimReliefRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegalInterimRelief(tblLegalInterimRelief objtblLegalInterimRelief)
{
   _tblLegalInterimReliefRepository.Update(objtblLegalInterimRelief);
   _unitOfWork.Commit();
 }
public void DeletetblLegalInterimRelief(tblLegalInterimRelief objtblLegalInterimRelief)
{
    _tblLegalInterimReliefRepository.Delete(objtblLegalInterimRelief);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegalInterimReliefRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegalInterimReliefRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegalInterimReliefRepository != null)
       {
           _tblLegalInterimReliefRepository.Dispose();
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
 ~tblLegalInterimReliefService()
 {
     Dispose();
 }
}
}
