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
public class EM_SubTitleService : IEM_SubTitleService
{
private readonly IEM_SubTitleRepository _EM_SubTitleRepository;
private readonly IUnitofWork _unitOfWork;
public EM_SubTitleService(IEM_SubTitleRepository objEM_SubTitleRepository, IUnitofWork unitOfWork)
{
 _EM_SubTitleRepository = objEM_SubTitleRepository;
 _unitOfWork = unitOfWork;
}
#region IEM_SubTitleService Members
public IEnumerable<EM_SubTitle> GetEM_SubTitles()
{
 return _EM_SubTitleRepository.GetAll();
}
public IQueryable<EM_SubTitle> GetEM_SubTitles(Expression<Func<EM_SubTitle, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _EM_SubTitleRepository.GetMany(where);
}
public EM_SubTitle GetEM_SubTitleById(int id)
{
 return _EM_SubTitleRepository.GetById(id);
}
public void InsertEM_SubTitle(EM_SubTitle objEM_SubTitle)
{
_EM_SubTitleRepository.Add(objEM_SubTitle);
_unitOfWork.Commit();
}
public void InsertBulkEM_SubTitle(IEnumerable<EM_SubTitle> objEM_SubTitle)
{
foreach (var item in objEM_SubTitle)
{
 _EM_SubTitleRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateEM_SubTitle(EM_SubTitle objEM_SubTitle)
{
   _EM_SubTitleRepository.Update(objEM_SubTitle);
   _unitOfWork.Commit();
 }
public void DeleteEM_SubTitle(EM_SubTitle objEM_SubTitle)
{
    _EM_SubTitleRepository.Delete(objEM_SubTitle);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _EM_SubTitleRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _EM_SubTitleRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_EM_SubTitleRepository != null)
       {
           _EM_SubTitleRepository.Dispose();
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
 ~EM_SubTitleService()
 {
     Dispose();
 }
}
}
