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
public class tblFileEnteredStatuService : ItblFileEnteredStatuService
{
private readonly ItblFileEnteredStatuRepository _tblFileEnteredStatuRepository;
private readonly IUnitofWork _unitOfWork;
public tblFileEnteredStatuService(ItblFileEnteredStatuRepository objtblFileEnteredStatuRepository, IUnitofWork unitOfWork)
{
 _tblFileEnteredStatuRepository = objtblFileEnteredStatuRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFileEnteredStatuService Members
public IEnumerable<tblFileEnteredStatu> GettblFileEnteredStatus()
{
 return _tblFileEnteredStatuRepository.GetAll();
}
public IQueryable<tblFileEnteredStatu> GettblFileEnteredStatus(Expression<Func<tblFileEnteredStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFileEnteredStatuRepository.GetMany(where);
}
public tblFileEnteredStatu GettblFileEnteredStatuById(int id)
{
 return _tblFileEnteredStatuRepository.GetById(id);
}
public void InserttblFileEnteredStatu(tblFileEnteredStatu objtblFileEnteredStatu)
{
_tblFileEnteredStatuRepository.Add(objtblFileEnteredStatu);
_unitOfWork.Commit();
}
public void InsertBulktblFileEnteredStatu(IEnumerable<tblFileEnteredStatu> objtblFileEnteredStatu)
{
foreach (var item in objtblFileEnteredStatu)
{
 _tblFileEnteredStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFileEnteredStatu(tblFileEnteredStatu objtblFileEnteredStatu)
{
   _tblFileEnteredStatuRepository.Update(objtblFileEnteredStatu);
   _unitOfWork.Commit();
 }
public void DeletetblFileEnteredStatu(tblFileEnteredStatu objtblFileEnteredStatu)
{
    _tblFileEnteredStatuRepository.Delete(objtblFileEnteredStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFileEnteredStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFileEnteredStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFileEnteredStatuRepository != null)
       {
           _tblFileEnteredStatuRepository.Dispose();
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
 ~tblFileEnteredStatuService()
 {
     Dispose();
 }
}
}
