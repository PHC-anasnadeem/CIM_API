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
public class SearchTypeService : ISearchTypeService
{
private readonly ISearchTypeRepository _SearchTypeRepository;
private readonly IUnitofWork _unitOfWork;
public SearchTypeService(ISearchTypeRepository objSearchTypeRepository, IUnitofWork unitOfWork)
{
 _SearchTypeRepository = objSearchTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ISearchTypeService Members
public IEnumerable<SearchType> GetSearchTypes()
{
 return _SearchTypeRepository.GetAll();
}
public IQueryable<SearchType> GetSearchTypes(Expression<Func<SearchType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _SearchTypeRepository.GetMany(where);
}
public SearchType GetSearchTypeById(int id)
{
 return _SearchTypeRepository.GetById(id);
}
public void InsertSearchType(SearchType objSearchType)
{
_SearchTypeRepository.Add(objSearchType);
_unitOfWork.Commit();
}
public void InsertBulkSearchType(IEnumerable<SearchType> objSearchType)
{
foreach (var item in objSearchType)
{
 _SearchTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateSearchType(SearchType objSearchType)
{
   _SearchTypeRepository.Update(objSearchType);
   _unitOfWork.Commit();
 }
public void DeleteSearchType(SearchType objSearchType)
{
    _SearchTypeRepository.Delete(objSearchType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _SearchTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _SearchTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_SearchTypeRepository != null)
       {
           _SearchTypeRepository.Dispose();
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
 ~SearchTypeService()
 {
     Dispose();
 }
}
}
