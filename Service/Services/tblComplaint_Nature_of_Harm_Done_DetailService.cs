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
public class tblComplaint_Nature_of_Harm_Done_DetailService : ItblComplaint_Nature_of_Harm_Done_DetailService
{
private readonly ItblComplaint_Nature_of_Harm_Done_DetailRepository _tblComplaint_Nature_of_Harm_Done_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_Nature_of_Harm_Done_DetailService(ItblComplaint_Nature_of_Harm_Done_DetailRepository objtblComplaint_Nature_of_Harm_Done_DetailRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_Nature_of_Harm_Done_DetailRepository = objtblComplaint_Nature_of_Harm_Done_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_Nature_of_Harm_Done_DetailService Members
public IEnumerable<tblComplaint_Nature_of_Harm_Done_Detail> GettblComplaint_Nature_of_Harm_Done_Details()
{
 return _tblComplaint_Nature_of_Harm_Done_DetailRepository.GetAll();
}
public IQueryable<tblComplaint_Nature_of_Harm_Done_Detail> GettblComplaint_Nature_of_Harm_Done_Details(Expression<Func<tblComplaint_Nature_of_Harm_Done_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_Nature_of_Harm_Done_DetailRepository.GetMany(where);
}
public tblComplaint_Nature_of_Harm_Done_Detail GettblComplaint_Nature_of_Harm_Done_DetailById(int id)
{
 return _tblComplaint_Nature_of_Harm_Done_DetailRepository.GetById(id);
}
public void InserttblComplaint_Nature_of_Harm_Done_Detail(tblComplaint_Nature_of_Harm_Done_Detail objtblComplaint_Nature_of_Harm_Done_Detail)
{
_tblComplaint_Nature_of_Harm_Done_DetailRepository.Add(objtblComplaint_Nature_of_Harm_Done_Detail);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_Nature_of_Harm_Done_Detail(IEnumerable<tblComplaint_Nature_of_Harm_Done_Detail> objtblComplaint_Nature_of_Harm_Done_Detail)
{
foreach (var item in objtblComplaint_Nature_of_Harm_Done_Detail)
{
 _tblComplaint_Nature_of_Harm_Done_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_Nature_of_Harm_Done_Detail(tblComplaint_Nature_of_Harm_Done_Detail objtblComplaint_Nature_of_Harm_Done_Detail)
{
   _tblComplaint_Nature_of_Harm_Done_DetailRepository.Update(objtblComplaint_Nature_of_Harm_Done_Detail);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_Nature_of_Harm_Done_Detail(tblComplaint_Nature_of_Harm_Done_Detail objtblComplaint_Nature_of_Harm_Done_Detail)
{
    _tblComplaint_Nature_of_Harm_Done_DetailRepository.Delete(objtblComplaint_Nature_of_Harm_Done_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_Nature_of_Harm_Done_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_Nature_of_Harm_Done_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_Nature_of_Harm_Done_DetailRepository != null)
       {
           _tblComplaint_Nature_of_Harm_Done_DetailRepository.Dispose();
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
 ~tblComplaint_Nature_of_Harm_Done_DetailService()
 {
     Dispose();
 }
}
}
