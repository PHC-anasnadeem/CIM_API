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
public class Litigation_File_DetailService : ILitigation_File_DetailService
{
private readonly ILitigation_File_DetailRepository _Litigation_File_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public Litigation_File_DetailService(ILitigation_File_DetailRepository objLitigation_File_DetailRepository, IUnitofWork unitOfWork)
{
 _Litigation_File_DetailRepository = objLitigation_File_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ILitigation_File_DetailService Members
public IEnumerable<Litigation_File_Detail> GetLitigation_File_Details()
{
 return _Litigation_File_DetailRepository.GetAll();
}
public IQueryable<Litigation_File_Detail> GetLitigation_File_Details(Expression<Func<Litigation_File_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Litigation_File_DetailRepository.GetMany(where);
}
public Litigation_File_Detail GetLitigation_File_DetailById(int id)
{
 return _Litigation_File_DetailRepository.GetById(id);
}
public void InsertLitigation_File_Detail(Litigation_File_Detail objLitigation_File_Detail)
{
_Litigation_File_DetailRepository.Add(objLitigation_File_Detail);
_unitOfWork.Commit();
}
public void InsertBulkLitigation_File_Detail(IEnumerable<Litigation_File_Detail> objLitigation_File_Detail)
{
foreach (var item in objLitigation_File_Detail)
{
 _Litigation_File_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLitigation_File_Detail(Litigation_File_Detail objLitigation_File_Detail)
{
   _Litigation_File_DetailRepository.Update(objLitigation_File_Detail);
   _unitOfWork.Commit();
 }
public void DeleteLitigation_File_Detail(Litigation_File_Detail objLitigation_File_Detail)
{
    _Litigation_File_DetailRepository.Delete(objLitigation_File_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Litigation_File_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Litigation_File_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Litigation_File_DetailRepository != null)
       {
           _Litigation_File_DetailRepository.Dispose();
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
 ~Litigation_File_DetailService()
 {
     Dispose();
 }
}
}
