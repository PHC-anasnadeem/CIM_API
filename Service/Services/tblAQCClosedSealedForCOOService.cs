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
public class tblAQCClosedSealedForCOOService : ItblAQCClosedSealedForCOOService
{
private readonly ItblAQCClosedSealedForCOORepository _tblAQCClosedSealedForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCClosedSealedForCOOService(ItblAQCClosedSealedForCOORepository objtblAQCClosedSealedForCOORepository, IUnitofWork unitOfWork)
{
 _tblAQCClosedSealedForCOORepository = objtblAQCClosedSealedForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCClosedSealedForCOOService Members
public IEnumerable<tblAQCClosedSealedForCOO> GettblAQCClosedSealedForCOOs()
{
 return _tblAQCClosedSealedForCOORepository.GetAll();
}
public IQueryable<tblAQCClosedSealedForCOO> GettblAQCClosedSealedForCOOs(Expression<Func<tblAQCClosedSealedForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCClosedSealedForCOORepository.GetMany(where);
}
public tblAQCClosedSealedForCOO GettblAQCClosedSealedForCOOById(int id)
{
 return _tblAQCClosedSealedForCOORepository.GetById(id);
}
public void InserttblAQCClosedSealedForCOO(tblAQCClosedSealedForCOO objtblAQCClosedSealedForCOO)
{
_tblAQCClosedSealedForCOORepository.Add(objtblAQCClosedSealedForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblAQCClosedSealedForCOO(IEnumerable<tblAQCClosedSealedForCOO> objtblAQCClosedSealedForCOO)
{
foreach (var item in objtblAQCClosedSealedForCOO)
{
 _tblAQCClosedSealedForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCClosedSealedForCOO(tblAQCClosedSealedForCOO objtblAQCClosedSealedForCOO)
{
   _tblAQCClosedSealedForCOORepository.Update(objtblAQCClosedSealedForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblAQCClosedSealedForCOO(tblAQCClosedSealedForCOO objtblAQCClosedSealedForCOO)
{
    _tblAQCClosedSealedForCOORepository.Delete(objtblAQCClosedSealedForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCClosedSealedForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCClosedSealedForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCClosedSealedForCOORepository != null)
       {
           _tblAQCClosedSealedForCOORepository.Dispose();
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
 ~tblAQCClosedSealedForCOOService()
 {
     Dispose();
 }
}
}
