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
public class tblFacilitatorMainService : ItblFacilitatorMainService
{
private readonly ItblFacilitatorMainRepository _tblFacilitatorMainRepository;
private readonly IUnitofWork _unitOfWork;
public tblFacilitatorMainService(ItblFacilitatorMainRepository objtblFacilitatorMainRepository, IUnitofWork unitOfWork)
{
 _tblFacilitatorMainRepository = objtblFacilitatorMainRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFacilitatorMainService Members
public IEnumerable<tblFacilitatorMain> GettblFacilitatorMains()
{
 return _tblFacilitatorMainRepository.GetAll();
}
public IQueryable<tblFacilitatorMain> GettblFacilitatorMains(Expression<Func<tblFacilitatorMain, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFacilitatorMainRepository.GetMany(where);
}
public tblFacilitatorMain GettblFacilitatorMainById(int id)
{
 return _tblFacilitatorMainRepository.GetById(id);
}
public void InserttblFacilitatorMain(tblFacilitatorMain objtblFacilitatorMain)
{
_tblFacilitatorMainRepository.Add(objtblFacilitatorMain);
_unitOfWork.Commit();
}
public void InsertBulktblFacilitatorMain(IEnumerable<tblFacilitatorMain> objtblFacilitatorMain)
{
foreach (var item in objtblFacilitatorMain)
{
 _tblFacilitatorMainRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFacilitatorMain(tblFacilitatorMain objtblFacilitatorMain)
{
   _tblFacilitatorMainRepository.Update(objtblFacilitatorMain);
   _unitOfWork.Commit();
 }
public void DeletetblFacilitatorMain(tblFacilitatorMain objtblFacilitatorMain)
{
    _tblFacilitatorMainRepository.Delete(objtblFacilitatorMain);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFacilitatorMainRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFacilitatorMainRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFacilitatorMainRepository != null)
       {
           _tblFacilitatorMainRepository.Dispose();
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
 ~tblFacilitatorMainService()
 {
     Dispose();
 }
}
}
