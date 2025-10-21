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
public class tblFacilitatorService : ItblFacilitatorService
{
private readonly ItblFacilitatorRepository _tblFacilitatorRepository;
private readonly IUnitofWork _unitOfWork;
public tblFacilitatorService(ItblFacilitatorRepository objtblFacilitatorRepository, IUnitofWork unitOfWork)
{
 _tblFacilitatorRepository = objtblFacilitatorRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFacilitatorService Members
public IEnumerable<tblFacilitator> GettblFacilitators()
{
 return _tblFacilitatorRepository.GetAll();
}
public IQueryable<tblFacilitator> GettblFacilitators(Expression<Func<tblFacilitator, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFacilitatorRepository.GetMany(where);
}
public tblFacilitator GettblFacilitatorById(int id)
{
 return _tblFacilitatorRepository.GetById(id);
}
public void InserttblFacilitator(tblFacilitator objtblFacilitator)
{
_tblFacilitatorRepository.Add(objtblFacilitator);
_unitOfWork.Commit();
}
public void InsertBulktblFacilitator(IEnumerable<tblFacilitator> objtblFacilitator)
{
foreach (var item in objtblFacilitator)
{
 _tblFacilitatorRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFacilitator(tblFacilitator objtblFacilitator)
{
   _tblFacilitatorRepository.Update(objtblFacilitator);
   _unitOfWork.Commit();
 }
public void DeletetblFacilitator(tblFacilitator objtblFacilitator)
{
    _tblFacilitatorRepository.Delete(objtblFacilitator);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFacilitatorRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFacilitatorRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFacilitatorRepository != null)
       {
           _tblFacilitatorRepository.Dispose();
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
 ~tblFacilitatorService()
 {
     Dispose();
 }
}
}
