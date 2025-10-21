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
public class tblMSDS_Downloaded_Documents_DetailService : ItblMSDS_Downloaded_Documents_DetailService
{
private readonly ItblMSDS_Downloaded_Documents_DetailRepository _tblMSDS_Downloaded_Documents_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblMSDS_Downloaded_Documents_DetailService(ItblMSDS_Downloaded_Documents_DetailRepository objtblMSDS_Downloaded_Documents_DetailRepository, IUnitofWork unitOfWork)
{
 _tblMSDS_Downloaded_Documents_DetailRepository = objtblMSDS_Downloaded_Documents_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMSDS_Downloaded_Documents_DetailService Members
public IEnumerable<tblMSDS_Downloaded_Documents_Detail> GettblMSDS_Downloaded_Documents_Details()
{
 return _tblMSDS_Downloaded_Documents_DetailRepository.GetAll();
}
public IQueryable<tblMSDS_Downloaded_Documents_Detail> GettblMSDS_Downloaded_Documents_Details(Expression<Func<tblMSDS_Downloaded_Documents_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMSDS_Downloaded_Documents_DetailRepository.GetMany(where);
}
public tblMSDS_Downloaded_Documents_Detail GettblMSDS_Downloaded_Documents_DetailById(int id)
{
 return _tblMSDS_Downloaded_Documents_DetailRepository.GetById(id);
}
public void InserttblMSDS_Downloaded_Documents_Detail(tblMSDS_Downloaded_Documents_Detail objtblMSDS_Downloaded_Documents_Detail)
{
_tblMSDS_Downloaded_Documents_DetailRepository.Add(objtblMSDS_Downloaded_Documents_Detail);
_unitOfWork.Commit();
}
public void InsertBulktblMSDS_Downloaded_Documents_Detail(IEnumerable<tblMSDS_Downloaded_Documents_Detail> objtblMSDS_Downloaded_Documents_Detail)
{
foreach (var item in objtblMSDS_Downloaded_Documents_Detail)
{
 _tblMSDS_Downloaded_Documents_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMSDS_Downloaded_Documents_Detail(tblMSDS_Downloaded_Documents_Detail objtblMSDS_Downloaded_Documents_Detail)
{
   _tblMSDS_Downloaded_Documents_DetailRepository.Update(objtblMSDS_Downloaded_Documents_Detail);
   _unitOfWork.Commit();
 }
public void DeletetblMSDS_Downloaded_Documents_Detail(tblMSDS_Downloaded_Documents_Detail objtblMSDS_Downloaded_Documents_Detail)
{
    _tblMSDS_Downloaded_Documents_DetailRepository.Delete(objtblMSDS_Downloaded_Documents_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMSDS_Downloaded_Documents_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMSDS_Downloaded_Documents_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMSDS_Downloaded_Documents_DetailRepository != null)
       {
           _tblMSDS_Downloaded_Documents_DetailRepository.Dispose();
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
 ~tblMSDS_Downloaded_Documents_DetailService()
 {
     Dispose();
 }
}
}
