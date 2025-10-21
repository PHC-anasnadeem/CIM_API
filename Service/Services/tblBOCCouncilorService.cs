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
public class tblBOCCouncilorService : ItblBOCCouncilorService
{
private readonly ItblBOCCouncilorRepository _tblBOCCouncilorRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCCouncilorService(ItblBOCCouncilorRepository objtblBOCCouncilorRepository, IUnitofWork unitOfWork)
{
 _tblBOCCouncilorRepository = objtblBOCCouncilorRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCCouncilorService Members
public IEnumerable<tblBOCCouncilor> GettblBOCCouncilors()
{
 return _tblBOCCouncilorRepository.GetAll();
}
public IQueryable<tblBOCCouncilor> GettblBOCCouncilors(Expression<Func<tblBOCCouncilor, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCCouncilorRepository.GetMany(where);
}
public tblBOCCouncilor GettblBOCCouncilorById(int id)
{
 return _tblBOCCouncilorRepository.GetById(id);
}
public void InserttblBOCCouncilor(tblBOCCouncilor objtblBOCCouncilor)
{
_tblBOCCouncilorRepository.Add(objtblBOCCouncilor);
_unitOfWork.Commit();
}
public void InsertBulktblBOCCouncilor(IEnumerable<tblBOCCouncilor> objtblBOCCouncilor)
{
foreach (var item in objtblBOCCouncilor)
{
 _tblBOCCouncilorRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCCouncilor(tblBOCCouncilor objtblBOCCouncilor)
{
   _tblBOCCouncilorRepository.Update(objtblBOCCouncilor);
   _unitOfWork.Commit();
 }
public void DeletetblBOCCouncilor(tblBOCCouncilor objtblBOCCouncilor)
{
    _tblBOCCouncilorRepository.Delete(objtblBOCCouncilor);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCCouncilorRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCCouncilorRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCCouncilorRepository != null)
       {
           _tblBOCCouncilorRepository.Dispose();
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
 ~tblBOCCouncilorService()
 {
     Dispose();
 }
}
}
