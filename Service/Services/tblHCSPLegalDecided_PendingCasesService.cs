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
public class tblHCSPLegalDecided_PendingCasesService : ItblHCSPLegalDecided_PendingCasesService
{
private readonly ItblHCSPLegalDecided_PendingCasesRepository _tblHCSPLegalDecided_PendingCasesRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSPLegalDecided_PendingCasesService(ItblHCSPLegalDecided_PendingCasesRepository objtblHCSPLegalDecided_PendingCasesRepository, IUnitofWork unitOfWork)
{
 _tblHCSPLegalDecided_PendingCasesRepository = objtblHCSPLegalDecided_PendingCasesRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSPLegalDecided_PendingCasesService Members
public IEnumerable<tblHCSPLegalDecided_PendingCases> GettblHCSPLegalDecided_PendingCasess()
{
 return _tblHCSPLegalDecided_PendingCasesRepository.GetAll();
}
public IQueryable<tblHCSPLegalDecided_PendingCases> GettblHCSPLegalDecided_PendingCasess(Expression<Func<tblHCSPLegalDecided_PendingCases, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSPLegalDecided_PendingCasesRepository.GetMany(where);
}
public tblHCSPLegalDecided_PendingCases GettblHCSPLegalDecided_PendingCasesById(int id)
{
 return _tblHCSPLegalDecided_PendingCasesRepository.GetById(id);
}
public void InserttblHCSPLegalDecided_PendingCases(tblHCSPLegalDecided_PendingCases objtblHCSPLegalDecided_PendingCases)
{
_tblHCSPLegalDecided_PendingCasesRepository.Add(objtblHCSPLegalDecided_PendingCases);
_unitOfWork.Commit();
}
public void InsertBulktblHCSPLegalDecided_PendingCases(IEnumerable<tblHCSPLegalDecided_PendingCases> objtblHCSPLegalDecided_PendingCases)
{
foreach (var item in objtblHCSPLegalDecided_PendingCases)
{
 _tblHCSPLegalDecided_PendingCasesRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSPLegalDecided_PendingCases(tblHCSPLegalDecided_PendingCases objtblHCSPLegalDecided_PendingCases)
{
   _tblHCSPLegalDecided_PendingCasesRepository.Update(objtblHCSPLegalDecided_PendingCases);
   _unitOfWork.Commit();
 }
public void DeletetblHCSPLegalDecided_PendingCases(tblHCSPLegalDecided_PendingCases objtblHCSPLegalDecided_PendingCases)
{
    _tblHCSPLegalDecided_PendingCasesRepository.Delete(objtblHCSPLegalDecided_PendingCases);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSPLegalDecided_PendingCasesRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSPLegalDecided_PendingCasesRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSPLegalDecided_PendingCasesRepository != null)
       {
           _tblHCSPLegalDecided_PendingCasesRepository.Dispose();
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
 ~tblHCSPLegalDecided_PendingCasesService()
 {
     Dispose();
 }
}
}
