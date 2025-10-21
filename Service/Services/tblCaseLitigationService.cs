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
public class tblCaseLitigationService : ItblCaseLitigationService
{
private readonly ItblCaseLitigationRepository _tblCaseLitigationRepository;
private readonly IUnitofWork _unitOfWork;
public tblCaseLitigationService(ItblCaseLitigationRepository objtblCaseLitigationRepository, IUnitofWork unitOfWork)
{
 _tblCaseLitigationRepository = objtblCaseLitigationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseLitigationService Members
public IEnumerable<tblCaseLitigation> GettblCaseLitigations()
{
 return _tblCaseLitigationRepository.GetAll();
}
public IQueryable<tblCaseLitigation> GettblCaseLitigations(Expression<Func<tblCaseLitigation, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseLitigationRepository.GetMany(where);
}
public tblCaseLitigation GettblCaseLitigationById(int id)
{
 return _tblCaseLitigationRepository.GetById(id);
}
public void InserttblCaseLitigation(tblCaseLitigation objtblCaseLitigation)
{
_tblCaseLitigationRepository.Add(objtblCaseLitigation);
_unitOfWork.Commit();
}
public void InsertBulktblCaseLitigation(IEnumerable<tblCaseLitigation> objtblCaseLitigation)
{
foreach (var item in objtblCaseLitigation)
{
 _tblCaseLitigationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseLitigation(tblCaseLitigation objtblCaseLitigation)
{
   _tblCaseLitigationRepository.Update(objtblCaseLitigation);
   _unitOfWork.Commit();
 }
public void DeletetblCaseLitigation(tblCaseLitigation objtblCaseLitigation)
{
    _tblCaseLitigationRepository.Delete(objtblCaseLitigation);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseLitigationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseLitigationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseLitigationRepository != null)
       {
           _tblCaseLitigationRepository.Dispose();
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
 ~tblCaseLitigationService()
 {
     Dispose();
 }
}
}
