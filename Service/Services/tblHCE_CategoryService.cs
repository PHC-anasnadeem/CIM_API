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
public class tblHCE_CategoryService : ItblHCE_CategoryService
{
private readonly ItblHCE_CategoryRepository _tblHCE_CategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCE_CategoryService(ItblHCE_CategoryRepository objtblHCE_CategoryRepository, IUnitofWork unitOfWork)
{
 _tblHCE_CategoryRepository = objtblHCE_CategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCE_CategoryService Members
public IEnumerable<tblHCE_Category> GettblHCE_Categorys()
{
 return _tblHCE_CategoryRepository.GetAll();
}
public IQueryable<tblHCE_Category> GettblHCE_Categorys(Expression<Func<tblHCE_Category, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCE_CategoryRepository.GetMany(where);
}
public tblHCE_Category GettblHCE_CategoryById(int id)
{
 return _tblHCE_CategoryRepository.GetById(id);
}
public void InserttblHCE_Category(tblHCE_Category objtblHCE_Category)
{
_tblHCE_CategoryRepository.Add(objtblHCE_Category);
_unitOfWork.Commit();
}
public void InsertBulktblHCE_Category(IEnumerable<tblHCE_Category> objtblHCE_Category)
{
foreach (var item in objtblHCE_Category)
{
 _tblHCE_CategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCE_Category(tblHCE_Category objtblHCE_Category)
{
   _tblHCE_CategoryRepository.Update(objtblHCE_Category);
   _unitOfWork.Commit();
 }
public void DeletetblHCE_Category(tblHCE_Category objtblHCE_Category)
{
    _tblHCE_CategoryRepository.Delete(objtblHCE_Category);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCE_CategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCE_CategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCE_CategoryRepository != null)
       {
           _tblHCE_CategoryRepository.Dispose();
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
 ~tblHCE_CategoryService()
 {
     Dispose();
 }
}
}
