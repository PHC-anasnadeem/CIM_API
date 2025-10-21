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
public class tblAQCTodayDailyReportForCOOService : ItblAQCTodayDailyReportForCOOService
{
private readonly ItblAQCTodayDailyReportForCOORepository _tblAQCTodayDailyReportForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCTodayDailyReportForCOOService(ItblAQCTodayDailyReportForCOORepository objtblAQCTodayDailyReportForCOORepository, IUnitofWork unitOfWork)
{
 _tblAQCTodayDailyReportForCOORepository = objtblAQCTodayDailyReportForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCTodayDailyReportForCOOService Members
public IEnumerable<tblAQCTodayDailyReportForCOO> GettblAQCTodayDailyReportForCOOs()
{
 return _tblAQCTodayDailyReportForCOORepository.GetAll();
}
public IQueryable<tblAQCTodayDailyReportForCOO> GettblAQCTodayDailyReportForCOOs(Expression<Func<tblAQCTodayDailyReportForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCTodayDailyReportForCOORepository.GetMany(where);
}
public tblAQCTodayDailyReportForCOO GettblAQCTodayDailyReportForCOOById(int id)
{
 return _tblAQCTodayDailyReportForCOORepository.GetById(id);
}
public void InserttblAQCTodayDailyReportForCOO(tblAQCTodayDailyReportForCOO objtblAQCTodayDailyReportForCOO)
{
_tblAQCTodayDailyReportForCOORepository.Add(objtblAQCTodayDailyReportForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblAQCTodayDailyReportForCOO(IEnumerable<tblAQCTodayDailyReportForCOO> objtblAQCTodayDailyReportForCOO)
{
foreach (var item in objtblAQCTodayDailyReportForCOO)
{
 _tblAQCTodayDailyReportForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCTodayDailyReportForCOO(tblAQCTodayDailyReportForCOO objtblAQCTodayDailyReportForCOO)
{
   _tblAQCTodayDailyReportForCOORepository.Update(objtblAQCTodayDailyReportForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblAQCTodayDailyReportForCOO(tblAQCTodayDailyReportForCOO objtblAQCTodayDailyReportForCOO)
{
    _tblAQCTodayDailyReportForCOORepository.Delete(objtblAQCTodayDailyReportForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCTodayDailyReportForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCTodayDailyReportForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCTodayDailyReportForCOORepository != null)
       {
           _tblAQCTodayDailyReportForCOORepository.Dispose();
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
 ~tblAQCTodayDailyReportForCOOService()
 {
     Dispose();
 }
}
}
