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
public class tblMobileSealedForCOOService : ItblMobileSealedForCOOService
{
private readonly ItblMobileSealedForCOORepository _tblMobileSealedForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileSealedForCOOService(ItblMobileSealedForCOORepository objtblMobileSealedForCOORepository, IUnitofWork unitOfWork)
{
 _tblMobileSealedForCOORepository = objtblMobileSealedForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileSealedForCOOService Members
public IEnumerable<tblMobileSealedForCOO> GettblMobileSealedForCOOs()
{
 return _tblMobileSealedForCOORepository.GetAll();
}
public IQueryable<tblMobileSealedForCOO> GettblMobileSealedForCOOs(Expression<Func<tblMobileSealedForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileSealedForCOORepository.GetMany(where);
}
public tblMobileSealedForCOO GettblMobileSealedForCOOById(int id)
{
 return _tblMobileSealedForCOORepository.GetById(id);
}
public void InserttblMobileSealedForCOO(tblMobileSealedForCOO objtblMobileSealedForCOO)
{
_tblMobileSealedForCOORepository.Add(objtblMobileSealedForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblMobileSealedForCOO(IEnumerable<tblMobileSealedForCOO> objtblMobileSealedForCOO)
{
foreach (var item in objtblMobileSealedForCOO)
{
 _tblMobileSealedForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileSealedForCOO(tblMobileSealedForCOO objtblMobileSealedForCOO)
{
   _tblMobileSealedForCOORepository.Update(objtblMobileSealedForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblMobileSealedForCOO(tblMobileSealedForCOO objtblMobileSealedForCOO)
{
    _tblMobileSealedForCOORepository.Delete(objtblMobileSealedForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileSealedForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileSealedForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileSealedForCOORepository != null)
       {
           _tblMobileSealedForCOORepository.Dispose();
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
 ~tblMobileSealedForCOOService()
 {
     Dispose();
 }
}
}
