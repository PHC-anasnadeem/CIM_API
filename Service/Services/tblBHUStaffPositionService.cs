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
public class tblBHUStaffPositionService : ItblBHUStaffPositionService
{
private readonly ItblBHUStaffPositionRepository _tblBHUStaffPositionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUStaffPositionService(ItblBHUStaffPositionRepository objtblBHUStaffPositionRepository, IUnitofWork unitOfWork)
{
 _tblBHUStaffPositionRepository = objtblBHUStaffPositionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUStaffPositionService Members
public IEnumerable<tblBHUStaffPosition> GettblBHUStaffPositions()
{
 return _tblBHUStaffPositionRepository.GetAll();
}
public IQueryable<tblBHUStaffPosition> GettblBHUStaffPositions(Expression<Func<tblBHUStaffPosition, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUStaffPositionRepository.GetMany(where);
}
public tblBHUStaffPosition GettblBHUStaffPositionById(int id)
{
 return _tblBHUStaffPositionRepository.GetById(id);
}
public void InserttblBHUStaffPosition(tblBHUStaffPosition objtblBHUStaffPosition)
{
_tblBHUStaffPositionRepository.Add(objtblBHUStaffPosition);
_unitOfWork.Commit();
}
public void InsertBulktblBHUStaffPosition(IEnumerable<tblBHUStaffPosition> objtblBHUStaffPosition)
{
foreach (var item in objtblBHUStaffPosition)
{
 _tblBHUStaffPositionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUStaffPosition(tblBHUStaffPosition objtblBHUStaffPosition)
{
   _tblBHUStaffPositionRepository.Update(objtblBHUStaffPosition);
   _unitOfWork.Commit();
 }
public void DeletetblBHUStaffPosition(tblBHUStaffPosition objtblBHUStaffPosition)
{
    _tblBHUStaffPositionRepository.Delete(objtblBHUStaffPosition);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUStaffPositionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUStaffPositionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUStaffPositionRepository != null)
       {
           _tblBHUStaffPositionRepository.Dispose();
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
 ~tblBHUStaffPositionService()
 {
     Dispose();
 }
}
}
