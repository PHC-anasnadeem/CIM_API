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
public class tblAQCNotSealedForCOOService : ItblAQCNotSealedForCOOService
{
private readonly ItblAQCNotSealedForCOORepository _tblAQCNotSealedForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCNotSealedForCOOService(ItblAQCNotSealedForCOORepository objtblAQCNotSealedForCOORepository, IUnitofWork unitOfWork)
{
 _tblAQCNotSealedForCOORepository = objtblAQCNotSealedForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCNotSealedForCOOService Members
public IEnumerable<tblAQCNotSealedForCOO> GettblAQCNotSealedForCOOs()
{
 return _tblAQCNotSealedForCOORepository.GetAll();
}
public IQueryable<tblAQCNotSealedForCOO> GettblAQCNotSealedForCOOs(Expression<Func<tblAQCNotSealedForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCNotSealedForCOORepository.GetMany(where);
}
public tblAQCNotSealedForCOO GettblAQCNotSealedForCOOById(int id)
{
 return _tblAQCNotSealedForCOORepository.GetById(id);
}
public void InserttblAQCNotSealedForCOO(tblAQCNotSealedForCOO objtblAQCNotSealedForCOO)
{
_tblAQCNotSealedForCOORepository.Add(objtblAQCNotSealedForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblAQCNotSealedForCOO(IEnumerable<tblAQCNotSealedForCOO> objtblAQCNotSealedForCOO)
{
foreach (var item in objtblAQCNotSealedForCOO)
{
 _tblAQCNotSealedForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCNotSealedForCOO(tblAQCNotSealedForCOO objtblAQCNotSealedForCOO)
{
   _tblAQCNotSealedForCOORepository.Update(objtblAQCNotSealedForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblAQCNotSealedForCOO(tblAQCNotSealedForCOO objtblAQCNotSealedForCOO)
{
    _tblAQCNotSealedForCOORepository.Delete(objtblAQCNotSealedForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCNotSealedForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCNotSealedForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCNotSealedForCOORepository != null)
       {
           _tblAQCNotSealedForCOORepository.Dispose();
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
 ~tblAQCNotSealedForCOOService()
 {
     Dispose();
 }
}
}
