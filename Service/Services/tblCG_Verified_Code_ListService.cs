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
public class tblCG_Verified_Code_ListService : ItblCG_Verified_Code_ListService
{
private readonly ItblCG_Verified_Code_ListRepository _tblCG_Verified_Code_ListRepository;
private readonly IUnitofWork _unitOfWork;
public tblCG_Verified_Code_ListService(ItblCG_Verified_Code_ListRepository objtblCG_Verified_Code_ListRepository, IUnitofWork unitOfWork)
{
 _tblCG_Verified_Code_ListRepository = objtblCG_Verified_Code_ListRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCG_Verified_Code_ListService Members
public IEnumerable<tblCG_Verified_Code_List> GettblCG_Verified_Code_Lists()
{
 return _tblCG_Verified_Code_ListRepository.GetAll();
}
public IQueryable<tblCG_Verified_Code_List> GettblCG_Verified_Code_Lists(Expression<Func<tblCG_Verified_Code_List, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCG_Verified_Code_ListRepository.GetMany(where);
}
public tblCG_Verified_Code_List GettblCG_Verified_Code_ListById(int id)
{
 return _tblCG_Verified_Code_ListRepository.GetById(id);
}
public void InserttblCG_Verified_Code_List(tblCG_Verified_Code_List objtblCG_Verified_Code_List)
{
_tblCG_Verified_Code_ListRepository.Add(objtblCG_Verified_Code_List);
_unitOfWork.Commit();
}
public void InsertBulktblCG_Verified_Code_List(IEnumerable<tblCG_Verified_Code_List> objtblCG_Verified_Code_List)
{
foreach (var item in objtblCG_Verified_Code_List)
{
 _tblCG_Verified_Code_ListRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCG_Verified_Code_List(tblCG_Verified_Code_List objtblCG_Verified_Code_List)
{
   _tblCG_Verified_Code_ListRepository.Update(objtblCG_Verified_Code_List);
   _unitOfWork.Commit();
 }
public void DeletetblCG_Verified_Code_List(tblCG_Verified_Code_List objtblCG_Verified_Code_List)
{
    _tblCG_Verified_Code_ListRepository.Delete(objtblCG_Verified_Code_List);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCG_Verified_Code_ListRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCG_Verified_Code_ListRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCG_Verified_Code_ListRepository != null)
       {
           _tblCG_Verified_Code_ListRepository.Dispose();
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
 ~tblCG_Verified_Code_ListService()
 {
     Dispose();
 }
}
}
