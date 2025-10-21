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
public class tblReportsURLService : ItblReportsURLService
{
private readonly ItblReportsURLRepository _tblReportsURLRepository;
private readonly IUnitofWork _unitOfWork;
public tblReportsURLService(ItblReportsURLRepository objtblReportsURLRepository, IUnitofWork unitOfWork)
{
 _tblReportsURLRepository = objtblReportsURLRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReportsURLService Members
public IEnumerable<tblReportsURL> GettblReportsURLs()
{
 return _tblReportsURLRepository.GetAll();
}
public IQueryable<tblReportsURL> GettblReportsURLs(Expression<Func<tblReportsURL, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReportsURLRepository.GetMany(where);
}
public tblReportsURL GettblReportsURLById(int id)
{
 return _tblReportsURLRepository.GetById(id);
}
public void InserttblReportsURL(tblReportsURL objtblReportsURL)
{
_tblReportsURLRepository.Add(objtblReportsURL);
_unitOfWork.Commit();
}
public void InsertBulktblReportsURL(IEnumerable<tblReportsURL> objtblReportsURL)
{
foreach (var item in objtblReportsURL)
{
 _tblReportsURLRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReportsURL(tblReportsURL objtblReportsURL)
{
   _tblReportsURLRepository.Update(objtblReportsURL);
   _unitOfWork.Commit();
 }
public void DeletetblReportsURL(tblReportsURL objtblReportsURL)
{
    _tblReportsURLRepository.Delete(objtblReportsURL);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReportsURLRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReportsURLRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReportsURLRepository != null)
       {
           _tblReportsURLRepository.Dispose();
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
 ~tblReportsURLService()
 {
     Dispose();
 }
}
}
