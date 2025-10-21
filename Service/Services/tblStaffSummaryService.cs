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
public class tblStaffSummaryService : ItblStaffSummaryService
{
private readonly ItblStaffSummaryRepository _tblStaffSummaryRepository;
private readonly IUnitofWork _unitOfWork;
public tblStaffSummaryService(ItblStaffSummaryRepository objtblStaffSummaryRepository, IUnitofWork unitOfWork)
{
 _tblStaffSummaryRepository = objtblStaffSummaryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStaffSummaryService Members
public IEnumerable<tblStaffSummary> GettblStaffSummarys()
{
 return _tblStaffSummaryRepository.GetAll();
}
public IQueryable<tblStaffSummary> GettblStaffSummarys(Expression<Func<tblStaffSummary, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStaffSummaryRepository.GetMany(where);
}
public tblStaffSummary GettblStaffSummaryById(int id)
{
 return _tblStaffSummaryRepository.GetById(id);
}
public void InserttblStaffSummary(tblStaffSummary objtblStaffSummary)
{
_tblStaffSummaryRepository.Add(objtblStaffSummary);
_unitOfWork.Commit();
}
public void InsertBulktblStaffSummary(IEnumerable<tblStaffSummary> objtblStaffSummary)
{
foreach (var item in objtblStaffSummary)
{
 _tblStaffSummaryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStaffSummary(tblStaffSummary objtblStaffSummary)
{
   _tblStaffSummaryRepository.Update(objtblStaffSummary);
   _unitOfWork.Commit();
 }
public void DeletetblStaffSummary(tblStaffSummary objtblStaffSummary)
{
    _tblStaffSummaryRepository.Delete(objtblStaffSummary);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStaffSummaryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStaffSummaryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStaffSummaryRepository != null)
       {
           _tblStaffSummaryRepository.Dispose();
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
 ~tblStaffSummaryService()
 {
     Dispose();
 }
}
}
