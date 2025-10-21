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
public class tblHR_Degree_TitleService : ItblHR_Degree_TitleService
{
private readonly ItblHR_Degree_TitleRepository _tblHR_Degree_TitleRepository;
private readonly IUnitofWork _unitOfWork;
public tblHR_Degree_TitleService(ItblHR_Degree_TitleRepository objtblHR_Degree_TitleRepository, IUnitofWork unitOfWork)
{
 _tblHR_Degree_TitleRepository = objtblHR_Degree_TitleRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHR_Degree_TitleService Members
public IEnumerable<tblHR_Degree_Title> GettblHR_Degree_Titles()
{
 return _tblHR_Degree_TitleRepository.GetAll();
}
public IQueryable<tblHR_Degree_Title> GettblHR_Degree_Titles(Expression<Func<tblHR_Degree_Title, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHR_Degree_TitleRepository.GetMany(where);
}
public tblHR_Degree_Title GettblHR_Degree_TitleById(int id)
{
 return _tblHR_Degree_TitleRepository.GetById(id);
}
public void InserttblHR_Degree_Title(tblHR_Degree_Title objtblHR_Degree_Title)
{
_tblHR_Degree_TitleRepository.Add(objtblHR_Degree_Title);
_unitOfWork.Commit();
}
public void InsertBulktblHR_Degree_Title(IEnumerable<tblHR_Degree_Title> objtblHR_Degree_Title)
{
foreach (var item in objtblHR_Degree_Title)
{
 _tblHR_Degree_TitleRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHR_Degree_Title(tblHR_Degree_Title objtblHR_Degree_Title)
{
   _tblHR_Degree_TitleRepository.Update(objtblHR_Degree_Title);
   _unitOfWork.Commit();
 }
public void DeletetblHR_Degree_Title(tblHR_Degree_Title objtblHR_Degree_Title)
{
    _tblHR_Degree_TitleRepository.Delete(objtblHR_Degree_Title);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHR_Degree_TitleRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHR_Degree_TitleRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHR_Degree_TitleRepository != null)
       {
           _tblHR_Degree_TitleRepository.Dispose();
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
 ~tblHR_Degree_TitleService()
 {
     Dispose();
 }
}
}
