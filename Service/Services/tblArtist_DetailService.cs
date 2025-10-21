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
public class tblArtist_DetailService : ItblArtist_DetailService
{
private readonly ItblArtist_DetailRepository _tblArtist_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblArtist_DetailService(ItblArtist_DetailRepository objtblArtist_DetailRepository, IUnitofWork unitOfWork)
{
 _tblArtist_DetailRepository = objtblArtist_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblArtist_DetailService Members
public IEnumerable<tblArtist_Detail> GettblArtist_Details()
{
 return _tblArtist_DetailRepository.GetAll();
}
public IQueryable<tblArtist_Detail> GettblArtist_Details(Expression<Func<tblArtist_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblArtist_DetailRepository.GetMany(where);
}
public tblArtist_Detail GettblArtist_DetailById(int id)
{
 return _tblArtist_DetailRepository.GetById(id);
}
public void InserttblArtist_Detail(tblArtist_Detail objtblArtist_Detail)
{
_tblArtist_DetailRepository.Add(objtblArtist_Detail);
_unitOfWork.Commit();
}
public void InsertBulktblArtist_Detail(IEnumerable<tblArtist_Detail> objtblArtist_Detail)
{
foreach (var item in objtblArtist_Detail)
{
 _tblArtist_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblArtist_Detail(tblArtist_Detail objtblArtist_Detail)
{
   _tblArtist_DetailRepository.Update(objtblArtist_Detail);
   _unitOfWork.Commit();
 }
public void DeletetblArtist_Detail(tblArtist_Detail objtblArtist_Detail)
{
    _tblArtist_DetailRepository.Delete(objtblArtist_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblArtist_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblArtist_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblArtist_DetailRepository != null)
       {
           _tblArtist_DetailRepository.Dispose();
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
 ~tblArtist_DetailService()
 {
     Dispose();
 }
}
}
