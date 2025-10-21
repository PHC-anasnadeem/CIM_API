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
public class tblcomplaint_multipleFollowUPService : Itblcomplaint_multipleFollowUPService
{
private readonly Itblcomplaint_multipleFollowUPRepository _tblcomplaint_multipleFollowUPRepository;
private readonly IUnitofWork _unitOfWork;
public tblcomplaint_multipleFollowUPService(Itblcomplaint_multipleFollowUPRepository objtblcomplaint_multipleFollowUPRepository, IUnitofWork unitOfWork)
{
 _tblcomplaint_multipleFollowUPRepository = objtblcomplaint_multipleFollowUPRepository;
 _unitOfWork = unitOfWork;
}
#region Itblcomplaint_multipleFollowUPService Members
public IEnumerable<tblcomplaint_multipleFollowUP> Gettblcomplaint_multipleFollowUPs()
{
 return _tblcomplaint_multipleFollowUPRepository.GetAll();
}
public IQueryable<tblcomplaint_multipleFollowUP> Gettblcomplaint_multipleFollowUPs(Expression<Func<tblcomplaint_multipleFollowUP, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblcomplaint_multipleFollowUPRepository.GetMany(where);
}
public tblcomplaint_multipleFollowUP Gettblcomplaint_multipleFollowUPById(int id)
{
 return _tblcomplaint_multipleFollowUPRepository.GetById(id);
}
public void Inserttblcomplaint_multipleFollowUP(tblcomplaint_multipleFollowUP objtblcomplaint_multipleFollowUP)
{
_tblcomplaint_multipleFollowUPRepository.Add(objtblcomplaint_multipleFollowUP);
_unitOfWork.Commit();
}
public void InsertBulktblcomplaint_multipleFollowUP(IEnumerable<tblcomplaint_multipleFollowUP> objtblcomplaint_multipleFollowUP)
{
foreach (var item in objtblcomplaint_multipleFollowUP)
{
 _tblcomplaint_multipleFollowUPRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetblcomplaint_multipleFollowUP(tblcomplaint_multipleFollowUP objtblcomplaint_multipleFollowUP)
{
   _tblcomplaint_multipleFollowUPRepository.Update(objtblcomplaint_multipleFollowUP);
   _unitOfWork.Commit();
 }
public void Deletetblcomplaint_multipleFollowUP(tblcomplaint_multipleFollowUP objtblcomplaint_multipleFollowUP)
{
    _tblcomplaint_multipleFollowUPRepository.Delete(objtblcomplaint_multipleFollowUP);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblcomplaint_multipleFollowUPRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblcomplaint_multipleFollowUPRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblcomplaint_multipleFollowUPRepository != null)
       {
           _tblcomplaint_multipleFollowUPRepository.Dispose();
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
 ~tblcomplaint_multipleFollowUPService()
 {
     Dispose();
 }
}
}
