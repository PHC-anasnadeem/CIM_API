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
public class tblMSDS_Document_DetailService : ItblMSDS_Document_DetailService
{
private readonly ItblMSDS_Document_DetailRepository _tblMSDS_Document_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblMSDS_Document_DetailService(ItblMSDS_Document_DetailRepository objtblMSDS_Document_DetailRepository, IUnitofWork unitOfWork)
{
 _tblMSDS_Document_DetailRepository = objtblMSDS_Document_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMSDS_Document_DetailService Members
public IEnumerable<tblMSDS_Document_Detail> GettblMSDS_Document_Details()
{
 return _tblMSDS_Document_DetailRepository.GetAll();
}
public IQueryable<tblMSDS_Document_Detail> GettblMSDS_Document_Details(Expression<Func<tblMSDS_Document_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMSDS_Document_DetailRepository.GetMany(where);
}
public tblMSDS_Document_Detail GettblMSDS_Document_DetailById(int id)
{
 return _tblMSDS_Document_DetailRepository.GetById(id);
}
public void InserttblMSDS_Document_Detail(tblMSDS_Document_Detail objtblMSDS_Document_Detail)
{
_tblMSDS_Document_DetailRepository.Add(objtblMSDS_Document_Detail);
_unitOfWork.Commit();
}
public void InsertBulktblMSDS_Document_Detail(IEnumerable<tblMSDS_Document_Detail> objtblMSDS_Document_Detail)
{
foreach (var item in objtblMSDS_Document_Detail)
{
 _tblMSDS_Document_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMSDS_Document_Detail(tblMSDS_Document_Detail objtblMSDS_Document_Detail)
{
   _tblMSDS_Document_DetailRepository.Update(objtblMSDS_Document_Detail);
   _unitOfWork.Commit();
 }
public void DeletetblMSDS_Document_Detail(tblMSDS_Document_Detail objtblMSDS_Document_Detail)
{
    _tblMSDS_Document_DetailRepository.Delete(objtblMSDS_Document_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMSDS_Document_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMSDS_Document_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMSDS_Document_DetailRepository != null)
       {
           _tblMSDS_Document_DetailRepository.Dispose();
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
 ~tblMSDS_Document_DetailService()
 {
     Dispose();
 }
}
}
