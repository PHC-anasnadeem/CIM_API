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
public class tblMobileRegStatuService : ItblMobileRegStatuService
{
private readonly ItblMobileRegStatuRepository _tblMobileRegStatuRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileRegStatuService(ItblMobileRegStatuRepository objtblMobileRegStatuRepository, IUnitofWork unitOfWork)
{
 _tblMobileRegStatuRepository = objtblMobileRegStatuRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileRegStatuService Members
public IEnumerable<tblMobileRegStatu> GettblMobileRegStatus()
{
 return _tblMobileRegStatuRepository.GetAll();
}
public IQueryable<tblMobileRegStatu> GettblMobileRegStatus(Expression<Func<tblMobileRegStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileRegStatuRepository.GetMany(where);
}
public tblMobileRegStatu GettblMobileRegStatuById(int id)
{
 return _tblMobileRegStatuRepository.GetById(id);
}
public void InserttblMobileRegStatu(tblMobileRegStatu objtblMobileRegStatu)
{
_tblMobileRegStatuRepository.Add(objtblMobileRegStatu);
_unitOfWork.Commit();
}
public void InsertBulktblMobileRegStatu(IEnumerable<tblMobileRegStatu> objtblMobileRegStatu)
{
foreach (var item in objtblMobileRegStatu)
{
 _tblMobileRegStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileRegStatu(tblMobileRegStatu objtblMobileRegStatu)
{
   _tblMobileRegStatuRepository.Update(objtblMobileRegStatu);
   _unitOfWork.Commit();
 }
public void DeletetblMobileRegStatu(tblMobileRegStatu objtblMobileRegStatu)
{
    _tblMobileRegStatuRepository.Delete(objtblMobileRegStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileRegStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileRegStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileRegStatuRepository != null)
       {
           _tblMobileRegStatuRepository.Dispose();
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
 ~tblMobileRegStatuService()
 {
     Dispose();
 }
}
}
