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
public class tblHSPForReportService : ItblHSPForReportService
{
private readonly ItblHSPForReportRepository _tblHSPForReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblHSPForReportService(ItblHSPForReportRepository objtblHSPForReportRepository, IUnitofWork unitOfWork)
{
 _tblHSPForReportRepository = objtblHSPForReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHSPForReportService Members
public IEnumerable<tblHSPForReport> GettblHSPForReports()
{
 return _tblHSPForReportRepository.GetAll();
}
public IQueryable<tblHSPForReport> GettblHSPForReports(Expression<Func<tblHSPForReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHSPForReportRepository.GetMany(where);
}
public tblHSPForReport GettblHSPForReportById(int id)
{
 return _tblHSPForReportRepository.GetById(id);
}
public void InserttblHSPForReport(tblHSPForReport objtblHSPForReport)
{
_tblHSPForReportRepository.Add(objtblHSPForReport);
_unitOfWork.Commit();
}
public void InsertBulktblHSPForReport(IEnumerable<tblHSPForReport> objtblHSPForReport)
{
foreach (var item in objtblHSPForReport)
{
 _tblHSPForReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHSPForReport(tblHSPForReport objtblHSPForReport)
{
   _tblHSPForReportRepository.Update(objtblHSPForReport);
   _unitOfWork.Commit();
 }
public void DeletetblHSPForReport(tblHSPForReport objtblHSPForReport)
{
    _tblHSPForReportRepository.Delete(objtblHSPForReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHSPForReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHSPForReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHSPForReportRepository != null)
       {
           _tblHSPForReportRepository.Dispose();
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
 ~tblHSPForReportService()
 {
     Dispose();
 }
}
}
