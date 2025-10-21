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
public class tblCourtService : ItblCourtService
{
private readonly ItblCourtRepository _tblCourtRepository;
private readonly IUnitofWork _unitOfWork;
public tblCourtService(ItblCourtRepository objtblCourtRepository, IUnitofWork unitOfWork)
{
 _tblCourtRepository = objtblCourtRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCourtService Members
public IEnumerable<tblCourt> GettblCourts()
{
 return _tblCourtRepository.GetAll();
}
public IQueryable<tblCourt> GettblCourts(Expression<Func<tblCourt, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCourtRepository.GetMany(where);
}
public tblCourt GettblCourtById(int id)
{
 return _tblCourtRepository.GetById(id);
}
public void InserttblCourt(tblCourt objtblCourt)
{
_tblCourtRepository.Add(objtblCourt);
_unitOfWork.Commit();
}
public void InsertBulktblCourt(IEnumerable<tblCourt> objtblCourt)
{
foreach (var item in objtblCourt)
{
 _tblCourtRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCourt(tblCourt objtblCourt)
{
   _tblCourtRepository.Update(objtblCourt);
   _unitOfWork.Commit();
 }
public void DeletetblCourt(tblCourt objtblCourt)
{
    _tblCourtRepository.Delete(objtblCourt);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCourtRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCourtRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCourtRepository != null)
       {
           _tblCourtRepository.Dispose();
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
 ~tblCourtService()
 {
     Dispose();
 }
}
}
