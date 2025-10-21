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
public class tblOrg_Type_newschemeService : ItblOrg_Type_newschemeService
{
private readonly ItblOrg_Type_newschemeRepository _tblOrg_Type_newschemeRepository;
private readonly IUnitofWork _unitOfWork;
public tblOrg_Type_newschemeService(ItblOrg_Type_newschemeRepository objtblOrg_Type_newschemeRepository, IUnitofWork unitOfWork)
{
 _tblOrg_Type_newschemeRepository = objtblOrg_Type_newschemeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblOrg_Type_newschemeService Members
public IEnumerable<tblOrg_Type_newscheme> GettblOrg_Type_newschemes()
{
 return _tblOrg_Type_newschemeRepository.GetAll();
}
public IQueryable<tblOrg_Type_newscheme> GettblOrg_Type_newschemes(Expression<Func<tblOrg_Type_newscheme, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblOrg_Type_newschemeRepository.GetMany(where);
}
public tblOrg_Type_newscheme GettblOrg_Type_newschemeById(int id)
{
 return _tblOrg_Type_newschemeRepository.GetById(id);
}
public void InserttblOrg_Type_newscheme(tblOrg_Type_newscheme objtblOrg_Type_newscheme)
{
_tblOrg_Type_newschemeRepository.Add(objtblOrg_Type_newscheme);
_unitOfWork.Commit();
}
public void InsertBulktblOrg_Type_newscheme(IEnumerable<tblOrg_Type_newscheme> objtblOrg_Type_newscheme)
{
foreach (var item in objtblOrg_Type_newscheme)
{
 _tblOrg_Type_newschemeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblOrg_Type_newscheme(tblOrg_Type_newscheme objtblOrg_Type_newscheme)
{
   _tblOrg_Type_newschemeRepository.Update(objtblOrg_Type_newscheme);
   _unitOfWork.Commit();
 }
public void DeletetblOrg_Type_newscheme(tblOrg_Type_newscheme objtblOrg_Type_newscheme)
{
    _tblOrg_Type_newschemeRepository.Delete(objtblOrg_Type_newscheme);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblOrg_Type_newschemeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblOrg_Type_newschemeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblOrg_Type_newschemeRepository != null)
       {
           _tblOrg_Type_newschemeRepository.Dispose();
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
 ~tblOrg_Type_newschemeService()
 {
     Dispose();
 }
}
}
