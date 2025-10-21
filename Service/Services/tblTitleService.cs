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
public class tblTitleService : ItblTitleService
{
private readonly ItblTitleRepository _tblTitleRepository;
private readonly IUnitofWork _unitOfWork;
public tblTitleService(ItblTitleRepository objtblTitleRepository, IUnitofWork unitOfWork)
{
 _tblTitleRepository = objtblTitleRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTitleService Members
public IEnumerable<tblTitle> GettblTitles()
{
 return _tblTitleRepository.GetAll();
}
public IQueryable<tblTitle> GettblTitles(Expression<Func<tblTitle, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTitleRepository.GetMany(where);
}
public tblTitle GettblTitleById(int id)
{
 return _tblTitleRepository.GetById(id);
}
public void InserttblTitle(tblTitle objtblTitle)
{
_tblTitleRepository.Add(objtblTitle);
_unitOfWork.Commit();
}
public void InsertBulktblTitle(IEnumerable<tblTitle> objtblTitle)
{
foreach (var item in objtblTitle)
{
 _tblTitleRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTitle(tblTitle objtblTitle)
{
   _tblTitleRepository.Update(objtblTitle);
   _unitOfWork.Commit();
 }
public void DeletetblTitle(tblTitle objtblTitle)
{
    _tblTitleRepository.Delete(objtblTitle);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTitleRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTitleRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTitleRepository != null)
       {
           _tblTitleRepository.Dispose();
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
 ~tblTitleService()
 {
     Dispose();
 }
}
}
