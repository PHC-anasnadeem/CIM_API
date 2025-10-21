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
public class tblMobileCurrentStatuService : ItblMobileCurrentStatuService
{
private readonly ItblMobileCurrentStatuRepository _tblMobileCurrentStatuRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileCurrentStatuService(ItblMobileCurrentStatuRepository objtblMobileCurrentStatuRepository, IUnitofWork unitOfWork)
{
 _tblMobileCurrentStatuRepository = objtblMobileCurrentStatuRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileCurrentStatuService Members
public IEnumerable<tblMobileCurrentStatu> GettblMobileCurrentStatus()
{
 return _tblMobileCurrentStatuRepository.GetAll();
}
public IQueryable<tblMobileCurrentStatu> GettblMobileCurrentStatus(Expression<Func<tblMobileCurrentStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileCurrentStatuRepository.GetMany(where);
}
public tblMobileCurrentStatu GettblMobileCurrentStatuById(int id)
{
 return _tblMobileCurrentStatuRepository.GetById(id);
}
public void InserttblMobileCurrentStatu(tblMobileCurrentStatu objtblMobileCurrentStatu)
{
_tblMobileCurrentStatuRepository.Add(objtblMobileCurrentStatu);
_unitOfWork.Commit();
}
public void InsertBulktblMobileCurrentStatu(IEnumerable<tblMobileCurrentStatu> objtblMobileCurrentStatu)
{
foreach (var item in objtblMobileCurrentStatu)
{
 _tblMobileCurrentStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileCurrentStatu(tblMobileCurrentStatu objtblMobileCurrentStatu)
{
   _tblMobileCurrentStatuRepository.Update(objtblMobileCurrentStatu);
   _unitOfWork.Commit();
 }
public void DeletetblMobileCurrentStatu(tblMobileCurrentStatu objtblMobileCurrentStatu)
{
    _tblMobileCurrentStatuRepository.Delete(objtblMobileCurrentStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileCurrentStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileCurrentStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileCurrentStatuRepository != null)
       {
           _tblMobileCurrentStatuRepository.Dispose();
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
 ~tblMobileCurrentStatuService()
 {
     Dispose();
 }
}
}
