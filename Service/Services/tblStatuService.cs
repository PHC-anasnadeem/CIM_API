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
public class tblStatuService : ItblStatuService
{
private readonly ItblStatuRepository _tblStatuRepository;
private readonly IUnitofWork _unitOfWork;
public tblStatuService(ItblStatuRepository objtblStatuRepository, IUnitofWork unitOfWork)
{
 _tblStatuRepository = objtblStatuRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStatuService Members
public IEnumerable<tblStatu> GettblStatus()
{
 return _tblStatuRepository.GetAll();
}
public IQueryable<tblStatu> GettblStatus(Expression<Func<tblStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStatuRepository.GetMany(where);
}
public tblStatu GettblStatuById(int id)
{
 return _tblStatuRepository.GetById(id);
}
public void InserttblStatu(tblStatu objtblStatu)
{
_tblStatuRepository.Add(objtblStatu);
_unitOfWork.Commit();
}
public void InsertBulktblStatu(IEnumerable<tblStatu> objtblStatu)
{
foreach (var item in objtblStatu)
{
 _tblStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStatu(tblStatu objtblStatu)
{
   _tblStatuRepository.Update(objtblStatu);
   _unitOfWork.Commit();
 }
public void DeletetblStatu(tblStatu objtblStatu)
{
    _tblStatuRepository.Delete(objtblStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStatuRepository != null)
       {
           _tblStatuRepository.Dispose();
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
 ~tblStatuService()
 {
     Dispose();
 }
}
}
