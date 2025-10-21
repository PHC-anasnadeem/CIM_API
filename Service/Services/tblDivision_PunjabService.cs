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
public class tblDivision_PunjabService : ItblDivision_PunjabService
{
private readonly ItblDivision_PunjabRepository _tblDivision_PunjabRepository;
private readonly IUnitofWork _unitOfWork;
public tblDivision_PunjabService(ItblDivision_PunjabRepository objtblDivision_PunjabRepository, IUnitofWork unitOfWork)
{
 _tblDivision_PunjabRepository = objtblDivision_PunjabRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDivision_PunjabService Members
public IEnumerable<tblDivision_Punjab> GettblDivision_Punjabs()
{
 return _tblDivision_PunjabRepository.GetAll();
}
public IQueryable<tblDivision_Punjab> GettblDivision_Punjabs(Expression<Func<tblDivision_Punjab, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDivision_PunjabRepository.GetMany(where);
}
public tblDivision_Punjab GettblDivision_PunjabById(int id)
{
 return _tblDivision_PunjabRepository.GetById(id);
}
public void InserttblDivision_Punjab(tblDivision_Punjab objtblDivision_Punjab)
{
_tblDivision_PunjabRepository.Add(objtblDivision_Punjab);
_unitOfWork.Commit();
}
public void InsertBulktblDivision_Punjab(IEnumerable<tblDivision_Punjab> objtblDivision_Punjab)
{
foreach (var item in objtblDivision_Punjab)
{
 _tblDivision_PunjabRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDivision_Punjab(tblDivision_Punjab objtblDivision_Punjab)
{
   _tblDivision_PunjabRepository.Update(objtblDivision_Punjab);
   _unitOfWork.Commit();
 }
public void DeletetblDivision_Punjab(tblDivision_Punjab objtblDivision_Punjab)
{
    _tblDivision_PunjabRepository.Delete(objtblDivision_Punjab);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDivision_PunjabRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDivision_PunjabRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDivision_PunjabRepository != null)
       {
           _tblDivision_PunjabRepository.Dispose();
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
 ~tblDivision_PunjabService()
 {
     Dispose();
 }
}
}
