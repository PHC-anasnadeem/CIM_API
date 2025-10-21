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
public class tblAQCDailyReportForCOOService : ItblAQCDailyReportForCOOService
{
private readonly ItblAQCDailyReportForCOORepository _tblAQCDailyReportForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCDailyReportForCOOService(ItblAQCDailyReportForCOORepository objtblAQCDailyReportForCOORepository, IUnitofWork unitOfWork)
{
 _tblAQCDailyReportForCOORepository = objtblAQCDailyReportForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCDailyReportForCOOService Members
public IEnumerable<tblAQCDailyReportForCOO> GettblAQCDailyReportForCOOs()
{
 return _tblAQCDailyReportForCOORepository.GetAll();
}
public IQueryable<tblAQCDailyReportForCOO> GettblAQCDailyReportForCOOs(Expression<Func<tblAQCDailyReportForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCDailyReportForCOORepository.GetMany(where);
}
public tblAQCDailyReportForCOO GettblAQCDailyReportForCOOById(int id)
{
 return _tblAQCDailyReportForCOORepository.GetById(id);
}
public void InserttblAQCDailyReportForCOO(tblAQCDailyReportForCOO objtblAQCDailyReportForCOO)
{
_tblAQCDailyReportForCOORepository.Add(objtblAQCDailyReportForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblAQCDailyReportForCOO(IEnumerable<tblAQCDailyReportForCOO> objtblAQCDailyReportForCOO)
{
foreach (var item in objtblAQCDailyReportForCOO)
{
 _tblAQCDailyReportForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCDailyReportForCOO(tblAQCDailyReportForCOO objtblAQCDailyReportForCOO)
{
   _tblAQCDailyReportForCOORepository.Update(objtblAQCDailyReportForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblAQCDailyReportForCOO(tblAQCDailyReportForCOO objtblAQCDailyReportForCOO)
{
    _tblAQCDailyReportForCOORepository.Delete(objtblAQCDailyReportForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCDailyReportForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCDailyReportForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCDailyReportForCOORepository != null)
       {
           _tblAQCDailyReportForCOORepository.Dispose();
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
 ~tblAQCDailyReportForCOOService()
 {
     Dispose();
 }
}
}
