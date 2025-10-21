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
public class tblBHUInfo_StaffPositionService : ItblBHUInfo_StaffPositionService
{
private readonly ItblBHUInfo_StaffPositionRepository _tblBHUInfo_StaffPositionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUInfo_StaffPositionService(ItblBHUInfo_StaffPositionRepository objtblBHUInfo_StaffPositionRepository, IUnitofWork unitOfWork)
{
 _tblBHUInfo_StaffPositionRepository = objtblBHUInfo_StaffPositionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUInfo_StaffPositionService Members
public IEnumerable<tblBHUInfo_StaffPosition> GettblBHUInfo_StaffPositions()
{
 return _tblBHUInfo_StaffPositionRepository.GetAll();
}
public IQueryable<tblBHUInfo_StaffPosition> GettblBHUInfo_StaffPositions(Expression<Func<tblBHUInfo_StaffPosition, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUInfo_StaffPositionRepository.GetMany(where);
}
public tblBHUInfo_StaffPosition GettblBHUInfo_StaffPositionById(int id)
{
 return _tblBHUInfo_StaffPositionRepository.GetById(id);
}
public void InserttblBHUInfo_StaffPosition(tblBHUInfo_StaffPosition objtblBHUInfo_StaffPosition)
{
_tblBHUInfo_StaffPositionRepository.Add(objtblBHUInfo_StaffPosition);
_unitOfWork.Commit();
}
public void InsertBulktblBHUInfo_StaffPosition(IEnumerable<tblBHUInfo_StaffPosition> objtblBHUInfo_StaffPosition)
{
foreach (var item in objtblBHUInfo_StaffPosition)
{
 _tblBHUInfo_StaffPositionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUInfo_StaffPosition(tblBHUInfo_StaffPosition objtblBHUInfo_StaffPosition)
{
   _tblBHUInfo_StaffPositionRepository.Update(objtblBHUInfo_StaffPosition);
   _unitOfWork.Commit();
 }
public void DeletetblBHUInfo_StaffPosition(tblBHUInfo_StaffPosition objtblBHUInfo_StaffPosition)
{
    _tblBHUInfo_StaffPositionRepository.Delete(objtblBHUInfo_StaffPosition);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUInfo_StaffPositionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUInfo_StaffPositionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUInfo_StaffPositionRepository != null)
       {
           _tblBHUInfo_StaffPositionRepository.Dispose();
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
 ~tblBHUInfo_StaffPositionService()
 {
     Dispose();
 }
}
}
