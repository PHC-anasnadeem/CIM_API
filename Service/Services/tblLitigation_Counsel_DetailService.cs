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
public class tblLitigation_Counsel_DetailService : ItblLitigation_Counsel_DetailService
{
private readonly ItblLitigation_Counsel_DetailRepository _tblLitigation_Counsel_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblLitigation_Counsel_DetailService(ItblLitigation_Counsel_DetailRepository objtblLitigation_Counsel_DetailRepository, IUnitofWork unitOfWork)
{
 _tblLitigation_Counsel_DetailRepository = objtblLitigation_Counsel_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLitigation_Counsel_DetailService Members
public IEnumerable<tblLitigation_Counsel_Detail> GettblLitigation_Counsel_Details()
{
 return _tblLitigation_Counsel_DetailRepository.GetAll();
}
public IQueryable<tblLitigation_Counsel_Detail> GettblLitigation_Counsel_Details(Expression<Func<tblLitigation_Counsel_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLitigation_Counsel_DetailRepository.GetMany(where);
}
public tblLitigation_Counsel_Detail GettblLitigation_Counsel_DetailById(int id)
{
 return _tblLitigation_Counsel_DetailRepository.GetById(id);
}
public void InserttblLitigation_Counsel_Detail(tblLitigation_Counsel_Detail objtblLitigation_Counsel_Detail)
{
_tblLitigation_Counsel_DetailRepository.Add(objtblLitigation_Counsel_Detail);
_unitOfWork.Commit();
}
public void InsertBulktblLitigation_Counsel_Detail(IEnumerable<tblLitigation_Counsel_Detail> objtblLitigation_Counsel_Detail)
{
foreach (var item in objtblLitigation_Counsel_Detail)
{
 _tblLitigation_Counsel_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLitigation_Counsel_Detail(tblLitigation_Counsel_Detail objtblLitigation_Counsel_Detail)
{
   _tblLitigation_Counsel_DetailRepository.Update(objtblLitigation_Counsel_Detail);
   _unitOfWork.Commit();
 }
public void DeletetblLitigation_Counsel_Detail(tblLitigation_Counsel_Detail objtblLitigation_Counsel_Detail)
{
    _tblLitigation_Counsel_DetailRepository.Delete(objtblLitigation_Counsel_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLitigation_Counsel_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLitigation_Counsel_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLitigation_Counsel_DetailRepository != null)
       {
           _tblLitigation_Counsel_DetailRepository.Dispose();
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
 ~tblLitigation_Counsel_DetailService()
 {
     Dispose();
 }
}
}
