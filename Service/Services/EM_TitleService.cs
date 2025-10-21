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
public class EM_TitleService : IEM_TitleService
{
private readonly IEM_TitleRepository _EM_TitleRepository;
private readonly IUnitofWork _unitOfWork;
public EM_TitleService(IEM_TitleRepository objEM_TitleRepository, IUnitofWork unitOfWork)
{
 _EM_TitleRepository = objEM_TitleRepository;
 _unitOfWork = unitOfWork;
}
#region IEM_TitleService Members
public IEnumerable<EM_Title> GetEM_Titles()
{
 return _EM_TitleRepository.GetAll();
}
public IQueryable<EM_Title> GetEM_Titles(Expression<Func<EM_Title, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _EM_TitleRepository.GetMany(where);
}
public EM_Title GetEM_TitleById(int id)
{
 return _EM_TitleRepository.GetById(id);
}
public void InsertEM_Title(EM_Title objEM_Title)
{
_EM_TitleRepository.Add(objEM_Title);
_unitOfWork.Commit();
}
public void InsertBulkEM_Title(IEnumerable<EM_Title> objEM_Title)
{
foreach (var item in objEM_Title)
{
 _EM_TitleRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateEM_Title(EM_Title objEM_Title)
{
   _EM_TitleRepository.Update(objEM_Title);
   _unitOfWork.Commit();
 }
public void DeleteEM_Title(EM_Title objEM_Title)
{
    _EM_TitleRepository.Delete(objEM_Title);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _EM_TitleRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _EM_TitleRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_EM_TitleRepository != null)
       {
           _EM_TitleRepository.Dispose();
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
 ~EM_TitleService()
 {
     Dispose();
 }
}
}
