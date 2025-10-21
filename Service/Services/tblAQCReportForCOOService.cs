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
public class tblAQCReportForCOOService : ItblAQCReportForCOOService
{
private readonly ItblAQCReportForCOORepository _tblAQCReportForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCReportForCOOService(ItblAQCReportForCOORepository objtblAQCReportForCOORepository, IUnitofWork unitOfWork)
{
 _tblAQCReportForCOORepository = objtblAQCReportForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCReportForCOOService Members
public IEnumerable<tblAQCReportForCOO> GettblAQCReportForCOOs()
{
 return _tblAQCReportForCOORepository.GetAll();
}
public IQueryable<tblAQCReportForCOO> GettblAQCReportForCOOs(Expression<Func<tblAQCReportForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCReportForCOORepository.GetMany(where);
}
public tblAQCReportForCOO GettblAQCReportForCOOById(int id)
{
 return _tblAQCReportForCOORepository.GetById(id);
}
public void InserttblAQCReportForCOO(tblAQCReportForCOO objtblAQCReportForCOO)
{
_tblAQCReportForCOORepository.Add(objtblAQCReportForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblAQCReportForCOO(IEnumerable<tblAQCReportForCOO> objtblAQCReportForCOO)
{
foreach (var item in objtblAQCReportForCOO)
{
 _tblAQCReportForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCReportForCOO(tblAQCReportForCOO objtblAQCReportForCOO)
{
   _tblAQCReportForCOORepository.Update(objtblAQCReportForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblAQCReportForCOO(tblAQCReportForCOO objtblAQCReportForCOO)
{
    _tblAQCReportForCOORepository.Delete(objtblAQCReportForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCReportForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCReportForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCReportForCOORepository != null)
       {
           _tblAQCReportForCOORepository.Dispose();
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
 ~tblAQCReportForCOOService()
 {
     Dispose();
 }
}
}
