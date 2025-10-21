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
public class tbl_CensusMapPWSService : Itbl_CensusMapPWSService
{
private readonly Itbl_CensusMapPWSRepository _tbl_CensusMapPWSRepository;
private readonly IUnitofWork _unitOfWork;
public tbl_CensusMapPWSService(Itbl_CensusMapPWSRepository objtbl_CensusMapPWSRepository, IUnitofWork unitOfWork)
{
 _tbl_CensusMapPWSRepository = objtbl_CensusMapPWSRepository;
 _unitOfWork = unitOfWork;
}
#region Itbl_CensusMapPWSService Members
public IEnumerable<tbl_CensusMapPWS> Gettbl_CensusMapPWSs()
{
 return _tbl_CensusMapPWSRepository.GetAll();
}
public IQueryable<tbl_CensusMapPWS> Gettbl_CensusMapPWSs(Expression<Func<tbl_CensusMapPWS, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbl_CensusMapPWSRepository.GetMany(where);
}
public tbl_CensusMapPWS Gettbl_CensusMapPWSById(int id)
{
 return _tbl_CensusMapPWSRepository.GetById(id);
}
public void Inserttbl_CensusMapPWS(tbl_CensusMapPWS objtbl_CensusMapPWS)
{
_tbl_CensusMapPWSRepository.Add(objtbl_CensusMapPWS);
_unitOfWork.Commit();
}
public void InsertBulktbl_CensusMapPWS(IEnumerable<tbl_CensusMapPWS> objtbl_CensusMapPWS)
{
foreach (var item in objtbl_CensusMapPWS)
{
 _tbl_CensusMapPWSRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetbl_CensusMapPWS(tbl_CensusMapPWS objtbl_CensusMapPWS)
{
   _tbl_CensusMapPWSRepository.Update(objtbl_CensusMapPWS);
   _unitOfWork.Commit();
 }
public void Deletetbl_CensusMapPWS(tbl_CensusMapPWS objtbl_CensusMapPWS)
{
    _tbl_CensusMapPWSRepository.Delete(objtbl_CensusMapPWS);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbl_CensusMapPWSRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbl_CensusMapPWSRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbl_CensusMapPWSRepository != null)
       {
           _tbl_CensusMapPWSRepository.Dispose();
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
 ~tbl_CensusMapPWSService()
 {
     Dispose();
 }
}
}
