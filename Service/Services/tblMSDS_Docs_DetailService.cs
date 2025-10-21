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
public class tblMSDS_Docs_DetailService : ItblMSDS_Docs_DetailService
{
private readonly ItblMSDS_Docs_DetailRepository _tblMSDS_Docs_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblMSDS_Docs_DetailService(ItblMSDS_Docs_DetailRepository objtblMSDS_Docs_DetailRepository, IUnitofWork unitOfWork)
{
 _tblMSDS_Docs_DetailRepository = objtblMSDS_Docs_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMSDS_Docs_DetailService Members
public IEnumerable<tblMSDS_Docs_Detail> GettblMSDS_Docs_Details()
{
 return _tblMSDS_Docs_DetailRepository.GetAll();
}
public IQueryable<tblMSDS_Docs_Detail> GettblMSDS_Docs_Details(Expression<Func<tblMSDS_Docs_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMSDS_Docs_DetailRepository.GetMany(where);
}
public tblMSDS_Docs_Detail GettblMSDS_Docs_DetailById(int id)
{
 return _tblMSDS_Docs_DetailRepository.GetById(id);
}
public void InserttblMSDS_Docs_Detail(tblMSDS_Docs_Detail objtblMSDS_Docs_Detail)
{
_tblMSDS_Docs_DetailRepository.Add(objtblMSDS_Docs_Detail);
_unitOfWork.Commit();
}
public void InsertBulktblMSDS_Docs_Detail(IEnumerable<tblMSDS_Docs_Detail> objtblMSDS_Docs_Detail)
{
foreach (var item in objtblMSDS_Docs_Detail)
{
 _tblMSDS_Docs_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMSDS_Docs_Detail(tblMSDS_Docs_Detail objtblMSDS_Docs_Detail)
{
   _tblMSDS_Docs_DetailRepository.Update(objtblMSDS_Docs_Detail);
   _unitOfWork.Commit();
 }
public void DeletetblMSDS_Docs_Detail(tblMSDS_Docs_Detail objtblMSDS_Docs_Detail)
{
    _tblMSDS_Docs_DetailRepository.Delete(objtblMSDS_Docs_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMSDS_Docs_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMSDS_Docs_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMSDS_Docs_DetailRepository != null)
       {
           _tblMSDS_Docs_DetailRepository.Dispose();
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
 ~tblMSDS_Docs_DetailService()
 {
     Dispose();
 }
}
}
