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
public class tblAQCReportingStatuService : ItblAQCReportingStatuService
{
private readonly ItblAQCReportingStatuRepository _tblAQCReportingStatuRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCReportingStatuService(ItblAQCReportingStatuRepository objtblAQCReportingStatuRepository, IUnitofWork unitOfWork)
{
 _tblAQCReportingStatuRepository = objtblAQCReportingStatuRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCReportingStatuService Members
public IEnumerable<tblAQCReportingStatu> GettblAQCReportingStatus()
{
 return _tblAQCReportingStatuRepository.GetAll();
}
public IQueryable<tblAQCReportingStatu> GettblAQCReportingStatus(Expression<Func<tblAQCReportingStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCReportingStatuRepository.GetMany(where);
}
public tblAQCReportingStatu GettblAQCReportingStatuById(int id)
{
 return _tblAQCReportingStatuRepository.GetById(id);
}
public void InserttblAQCReportingStatu(tblAQCReportingStatu objtblAQCReportingStatu)
{
_tblAQCReportingStatuRepository.Add(objtblAQCReportingStatu);
_unitOfWork.Commit();
}
public void InsertBulktblAQCReportingStatu(IEnumerable<tblAQCReportingStatu> objtblAQCReportingStatu)
{
foreach (var item in objtblAQCReportingStatu)
{
 _tblAQCReportingStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCReportingStatu(tblAQCReportingStatu objtblAQCReportingStatu)
{
   _tblAQCReportingStatuRepository.Update(objtblAQCReportingStatu);
   _unitOfWork.Commit();
 }
public void DeletetblAQCReportingStatu(tblAQCReportingStatu objtblAQCReportingStatu)
{
    _tblAQCReportingStatuRepository.Delete(objtblAQCReportingStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCReportingStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCReportingStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCReportingStatuRepository != null)
       {
           _tblAQCReportingStatuRepository.Dispose();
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
 ~tblAQCReportingStatuService()
 {
     Dispose();
 }
}
}
