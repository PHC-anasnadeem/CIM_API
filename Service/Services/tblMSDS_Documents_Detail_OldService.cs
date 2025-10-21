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
public class tblMSDS_Documents_Detail_OldService : ItblMSDS_Documents_Detail_OldService
{
private readonly ItblMSDS_Documents_Detail_OldRepository _tblMSDS_Documents_Detail_OldRepository;
private readonly IUnitofWork _unitOfWork;
public tblMSDS_Documents_Detail_OldService(ItblMSDS_Documents_Detail_OldRepository objtblMSDS_Documents_Detail_OldRepository, IUnitofWork unitOfWork)
{
 _tblMSDS_Documents_Detail_OldRepository = objtblMSDS_Documents_Detail_OldRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMSDS_Documents_Detail_OldService Members
public IEnumerable<tblMSDS_Documents_Detail_Old> GettblMSDS_Documents_Detail_Olds()
{
 return _tblMSDS_Documents_Detail_OldRepository.GetAll();
}
public IQueryable<tblMSDS_Documents_Detail_Old> GettblMSDS_Documents_Detail_Olds(Expression<Func<tblMSDS_Documents_Detail_Old, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMSDS_Documents_Detail_OldRepository.GetMany(where);
}
public tblMSDS_Documents_Detail_Old GettblMSDS_Documents_Detail_OldById(int id)
{
 return _tblMSDS_Documents_Detail_OldRepository.GetById(id);
}
public void InserttblMSDS_Documents_Detail_Old(tblMSDS_Documents_Detail_Old objtblMSDS_Documents_Detail_Old)
{
_tblMSDS_Documents_Detail_OldRepository.Add(objtblMSDS_Documents_Detail_Old);
_unitOfWork.Commit();
}
public void InsertBulktblMSDS_Documents_Detail_Old(IEnumerable<tblMSDS_Documents_Detail_Old> objtblMSDS_Documents_Detail_Old)
{
foreach (var item in objtblMSDS_Documents_Detail_Old)
{
 _tblMSDS_Documents_Detail_OldRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMSDS_Documents_Detail_Old(tblMSDS_Documents_Detail_Old objtblMSDS_Documents_Detail_Old)
{
   _tblMSDS_Documents_Detail_OldRepository.Update(objtblMSDS_Documents_Detail_Old);
   _unitOfWork.Commit();
 }
public void DeletetblMSDS_Documents_Detail_Old(tblMSDS_Documents_Detail_Old objtblMSDS_Documents_Detail_Old)
{
    _tblMSDS_Documents_Detail_OldRepository.Delete(objtblMSDS_Documents_Detail_Old);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMSDS_Documents_Detail_OldRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMSDS_Documents_Detail_OldRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMSDS_Documents_Detail_OldRepository != null)
       {
           _tblMSDS_Documents_Detail_OldRepository.Dispose();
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
 ~tblMSDS_Documents_Detail_OldService()
 {
     Dispose();
 }
}
}
