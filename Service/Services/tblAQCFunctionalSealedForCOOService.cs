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
public class tblAQCFunctionalSealedForCOOService : ItblAQCFunctionalSealedForCOOService
{
private readonly ItblAQCFunctionalSealedForCOORepository _tblAQCFunctionalSealedForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCFunctionalSealedForCOOService(ItblAQCFunctionalSealedForCOORepository objtblAQCFunctionalSealedForCOORepository, IUnitofWork unitOfWork)
{
 _tblAQCFunctionalSealedForCOORepository = objtblAQCFunctionalSealedForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCFunctionalSealedForCOOService Members
public IEnumerable<tblAQCFunctionalSealedForCOO> GettblAQCFunctionalSealedForCOOs()
{
 return _tblAQCFunctionalSealedForCOORepository.GetAll();
}
public IQueryable<tblAQCFunctionalSealedForCOO> GettblAQCFunctionalSealedForCOOs(Expression<Func<tblAQCFunctionalSealedForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCFunctionalSealedForCOORepository.GetMany(where);
}
public tblAQCFunctionalSealedForCOO GettblAQCFunctionalSealedForCOOById(int id)
{
 return _tblAQCFunctionalSealedForCOORepository.GetById(id);
}
public void InserttblAQCFunctionalSealedForCOO(tblAQCFunctionalSealedForCOO objtblAQCFunctionalSealedForCOO)
{
_tblAQCFunctionalSealedForCOORepository.Add(objtblAQCFunctionalSealedForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblAQCFunctionalSealedForCOO(IEnumerable<tblAQCFunctionalSealedForCOO> objtblAQCFunctionalSealedForCOO)
{
foreach (var item in objtblAQCFunctionalSealedForCOO)
{
 _tblAQCFunctionalSealedForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCFunctionalSealedForCOO(tblAQCFunctionalSealedForCOO objtblAQCFunctionalSealedForCOO)
{
   _tblAQCFunctionalSealedForCOORepository.Update(objtblAQCFunctionalSealedForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblAQCFunctionalSealedForCOO(tblAQCFunctionalSealedForCOO objtblAQCFunctionalSealedForCOO)
{
    _tblAQCFunctionalSealedForCOORepository.Delete(objtblAQCFunctionalSealedForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCFunctionalSealedForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCFunctionalSealedForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCFunctionalSealedForCOORepository != null)
       {
           _tblAQCFunctionalSealedForCOORepository.Dispose();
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
 ~tblAQCFunctionalSealedForCOOService()
 {
     Dispose();
 }
}
}
