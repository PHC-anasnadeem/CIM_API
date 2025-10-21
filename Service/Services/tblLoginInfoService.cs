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
public class tblLoginInfoService : ItblLoginInfoService
{
private readonly ItblLoginInfoRepository _tblLoginInfoRepository;
private readonly IUnitofWork _unitOfWork;
public tblLoginInfoService(ItblLoginInfoRepository objtblLoginInfoRepository, IUnitofWork unitOfWork)
{
 _tblLoginInfoRepository = objtblLoginInfoRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLoginInfoService Members
public IEnumerable<tblLoginInfo> GettblLoginInfos()
{
 return _tblLoginInfoRepository.GetAll();
}
public IQueryable<tblLoginInfo> GettblLoginInfos(Expression<Func<tblLoginInfo, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLoginInfoRepository.GetMany(where);
}
public tblLoginInfo GettblLoginInfoById(int id)
{
 return _tblLoginInfoRepository.GetById(id);
}
public void InserttblLoginInfo(tblLoginInfo objtblLoginInfo)
{
_tblLoginInfoRepository.Add(objtblLoginInfo);
_unitOfWork.Commit();
}
public void InsertBulktblLoginInfo(IEnumerable<tblLoginInfo> objtblLoginInfo)
{
foreach (var item in objtblLoginInfo)
{
 _tblLoginInfoRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLoginInfo(tblLoginInfo objtblLoginInfo)
{
   _tblLoginInfoRepository.Update(objtblLoginInfo);
   _unitOfWork.Commit();
 }
public void DeletetblLoginInfo(tblLoginInfo objtblLoginInfo)
{
    _tblLoginInfoRepository.Delete(objtblLoginInfo);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLoginInfoRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLoginInfoRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLoginInfoRepository != null)
       {
           _tblLoginInfoRepository.Dispose();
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
 ~tblLoginInfoService()
 {
     Dispose();
 }
}
}
