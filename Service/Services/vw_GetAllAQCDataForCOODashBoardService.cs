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
public class vw_GetAllAQCDataForCOODashBoardService : Ivw_GetAllAQCDataForCOODashBoardService
{
private readonly Ivw_GetAllAQCDataForCOODashBoardRepository _vw_GetAllAQCDataForCOODashBoardRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllAQCDataForCOODashBoardService(Ivw_GetAllAQCDataForCOODashBoardRepository objvw_GetAllAQCDataForCOODashBoardRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllAQCDataForCOODashBoardRepository = objvw_GetAllAQCDataForCOODashBoardRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllAQCDataForCOODashBoardService Members
public IEnumerable<vw_GetAllAQCDataForCOODashBoard> Getvw_GetAllAQCDataForCOODashBoards()
{
 return _vw_GetAllAQCDataForCOODashBoardRepository.GetAll();
}
public IQueryable<vw_GetAllAQCDataForCOODashBoard> Getvw_GetAllAQCDataForCOODashBoards(Expression<Func<vw_GetAllAQCDataForCOODashBoard, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllAQCDataForCOODashBoardRepository.GetMany(where);
}
public vw_GetAllAQCDataForCOODashBoard Getvw_GetAllAQCDataForCOODashBoardById(int id)
{
 return _vw_GetAllAQCDataForCOODashBoardRepository.GetById(id);
}
public void Insertvw_GetAllAQCDataForCOODashBoard(vw_GetAllAQCDataForCOODashBoard objvw_GetAllAQCDataForCOODashBoard)
{
_vw_GetAllAQCDataForCOODashBoardRepository.Add(objvw_GetAllAQCDataForCOODashBoard);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllAQCDataForCOODashBoard(IEnumerable<vw_GetAllAQCDataForCOODashBoard> objvw_GetAllAQCDataForCOODashBoard)
{
foreach (var item in objvw_GetAllAQCDataForCOODashBoard)
{
 _vw_GetAllAQCDataForCOODashBoardRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllAQCDataForCOODashBoard(vw_GetAllAQCDataForCOODashBoard objvw_GetAllAQCDataForCOODashBoard)
{
   _vw_GetAllAQCDataForCOODashBoardRepository.Update(objvw_GetAllAQCDataForCOODashBoard);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllAQCDataForCOODashBoard(vw_GetAllAQCDataForCOODashBoard objvw_GetAllAQCDataForCOODashBoard)
{
    _vw_GetAllAQCDataForCOODashBoardRepository.Delete(objvw_GetAllAQCDataForCOODashBoard);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllAQCDataForCOODashBoardRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllAQCDataForCOODashBoardRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllAQCDataForCOODashBoardRepository != null)
       {
           _vw_GetAllAQCDataForCOODashBoardRepository.Dispose();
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
 ~vw_GetAllAQCDataForCOODashBoardService()
 {
     Dispose();
 }
}
}
