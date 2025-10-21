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
public class tblReportService : ItblReportService
{
private readonly ItblReportRepository _tblReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblReportService(ItblReportRepository objtblReportRepository, IUnitofWork unitOfWork)
{
 _tblReportRepository = objtblReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReportService Members
public IEnumerable<tblReport> GettblReports()
{
 return _tblReportRepository.GetAll();
}
public IQueryable<tblReport> GettblReports(Expression<Func<tblReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReportRepository.GetMany(where);
}
public tblReport GettblReportById(int id)
{
 return _tblReportRepository.GetById(id);
}
public void InserttblReport(tblReport objtblReport)
{
_tblReportRepository.Add(objtblReport);
_unitOfWork.Commit();
}
public void InsertBulktblReport(IEnumerable<tblReport> objtblReport)
{
foreach (var item in objtblReport)
{
 _tblReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReport(tblReport objtblReport)
{
   _tblReportRepository.Update(objtblReport);
   _unitOfWork.Commit();
 }
public void DeletetblReport(tblReport objtblReport)
{
    _tblReportRepository.Delete(objtblReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReportRepository != null)
       {
           _tblReportRepository.Dispose();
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
 ~tblReportService()
 {
     Dispose();
 }
}
}
