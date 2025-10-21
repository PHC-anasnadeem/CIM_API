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
public class tblLegalDisposalNatureService : ItblLegalDisposalNatureService
{
private readonly ItblLegalDisposalNatureRepository _tblLegalDisposalNatureRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegalDisposalNatureService(ItblLegalDisposalNatureRepository objtblLegalDisposalNatureRepository, IUnitofWork unitOfWork)
{
 _tblLegalDisposalNatureRepository = objtblLegalDisposalNatureRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegalDisposalNatureService Members
public IEnumerable<tblLegalDisposalNature> GettblLegalDisposalNatures()
{
 return _tblLegalDisposalNatureRepository.GetAll();
}
public IQueryable<tblLegalDisposalNature> GettblLegalDisposalNatures(Expression<Func<tblLegalDisposalNature, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegalDisposalNatureRepository.GetMany(where);
}
public tblLegalDisposalNature GettblLegalDisposalNatureById(int id)
{
 return _tblLegalDisposalNatureRepository.GetById(id);
}
public void InserttblLegalDisposalNature(tblLegalDisposalNature objtblLegalDisposalNature)
{
_tblLegalDisposalNatureRepository.Add(objtblLegalDisposalNature);
_unitOfWork.Commit();
}
public void InsertBulktblLegalDisposalNature(IEnumerable<tblLegalDisposalNature> objtblLegalDisposalNature)
{
foreach (var item in objtblLegalDisposalNature)
{
 _tblLegalDisposalNatureRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegalDisposalNature(tblLegalDisposalNature objtblLegalDisposalNature)
{
   _tblLegalDisposalNatureRepository.Update(objtblLegalDisposalNature);
   _unitOfWork.Commit();
 }
public void DeletetblLegalDisposalNature(tblLegalDisposalNature objtblLegalDisposalNature)
{
    _tblLegalDisposalNatureRepository.Delete(objtblLegalDisposalNature);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegalDisposalNatureRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegalDisposalNatureRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegalDisposalNatureRepository != null)
       {
           _tblLegalDisposalNatureRepository.Dispose();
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
 ~tblLegalDisposalNatureService()
 {
     Dispose();
 }
}
}
