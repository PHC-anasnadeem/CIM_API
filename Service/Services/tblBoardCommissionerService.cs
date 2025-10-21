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
public class tblBoardCommissionerService : ItblBoardCommissionerService
{
private readonly ItblBoardCommissionerRepository _tblBoardCommissionerRepository;
private readonly IUnitofWork _unitOfWork;
public tblBoardCommissionerService(ItblBoardCommissionerRepository objtblBoardCommissionerRepository, IUnitofWork unitOfWork)
{
 _tblBoardCommissionerRepository = objtblBoardCommissionerRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBoardCommissionerService Members
public IEnumerable<tblBoardCommissioner> GettblBoardCommissioners()
{
 return _tblBoardCommissionerRepository.GetAll();
}
public IQueryable<tblBoardCommissioner> GettblBoardCommissioners(Expression<Func<tblBoardCommissioner, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBoardCommissionerRepository.GetMany(where);
}
public tblBoardCommissioner GettblBoardCommissionerById(int id)
{
 return _tblBoardCommissionerRepository.GetById(id);
}
public void InserttblBoardCommissioner(tblBoardCommissioner objtblBoardCommissioner)
{
_tblBoardCommissionerRepository.Add(objtblBoardCommissioner);
_unitOfWork.Commit();
}
public void InsertBulktblBoardCommissioner(IEnumerable<tblBoardCommissioner> objtblBoardCommissioner)
{
foreach (var item in objtblBoardCommissioner)
{
 _tblBoardCommissionerRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBoardCommissioner(tblBoardCommissioner objtblBoardCommissioner)
{
   _tblBoardCommissionerRepository.Update(objtblBoardCommissioner);
   _unitOfWork.Commit();
 }
public void DeletetblBoardCommissioner(tblBoardCommissioner objtblBoardCommissioner)
{
    _tblBoardCommissionerRepository.Delete(objtblBoardCommissioner);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBoardCommissionerRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBoardCommissionerRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBoardCommissionerRepository != null)
       {
           _tblBoardCommissionerRepository.Dispose();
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
 ~tblBoardCommissionerService()
 {
     Dispose();
 }
}
}
