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
public class tblCaseWorkerReportService : ItblCaseWorkerReportService
{
private readonly ItblCaseWorkerReportRepository _tblCaseWorkerReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblCaseWorkerReportService(ItblCaseWorkerReportRepository objtblCaseWorkerReportRepository, IUnitofWork unitOfWork)
{
 _tblCaseWorkerReportRepository = objtblCaseWorkerReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseWorkerReportService Members
public IEnumerable<tblCaseWorkerReport> GettblCaseWorkerReports()
{
 return _tblCaseWorkerReportRepository.GetAll();
}
public IQueryable<tblCaseWorkerReport> GettblCaseWorkerReports(Expression<Func<tblCaseWorkerReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseWorkerReportRepository.GetMany(where);
}
public tblCaseWorkerReport GettblCaseWorkerReportById(int id)
{
 return _tblCaseWorkerReportRepository.GetById(id);
}
public void InserttblCaseWorkerReport(tblCaseWorkerReport objtblCaseWorkerReport)
{
_tblCaseWorkerReportRepository.Add(objtblCaseWorkerReport);
_unitOfWork.Commit();
}
public void InsertBulktblCaseWorkerReport(IEnumerable<tblCaseWorkerReport> objtblCaseWorkerReport)
{
foreach (var item in objtblCaseWorkerReport)
{
 _tblCaseWorkerReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseWorkerReport(tblCaseWorkerReport objtblCaseWorkerReport)
{
   _tblCaseWorkerReportRepository.Update(objtblCaseWorkerReport);
   _unitOfWork.Commit();
 }
public void DeletetblCaseWorkerReport(tblCaseWorkerReport objtblCaseWorkerReport)
{
    _tblCaseWorkerReportRepository.Delete(objtblCaseWorkerReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseWorkerReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseWorkerReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseWorkerReportRepository != null)
       {
           _tblCaseWorkerReportRepository.Dispose();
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
 ~tblCaseWorkerReportService()
 {
     Dispose();
 }
}
}
