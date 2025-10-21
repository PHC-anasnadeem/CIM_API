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
public class tblInspectionSurvayerService : ItblInspectionSurvayerService
{
private readonly ItblInspectionSurvayerRepository _tblInspectionSurvayerRepository;
private readonly IUnitofWork _unitOfWork;
public tblInspectionSurvayerService(ItblInspectionSurvayerRepository objtblInspectionSurvayerRepository, IUnitofWork unitOfWork)
{
 _tblInspectionSurvayerRepository = objtblInspectionSurvayerRepository;
 _unitOfWork = unitOfWork;
}
#region ItblInspectionSurvayerService Members
public IEnumerable<tblInspectionSurvayer> GettblInspectionSurvayers()
{
 return _tblInspectionSurvayerRepository.GetAll();
}
public IQueryable<tblInspectionSurvayer> GettblInspectionSurvayers(Expression<Func<tblInspectionSurvayer, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblInspectionSurvayerRepository.GetMany(where);
}
public tblInspectionSurvayer GettblInspectionSurvayerById(int id)
{
 return _tblInspectionSurvayerRepository.GetById(id);
}
public void InserttblInspectionSurvayer(tblInspectionSurvayer objtblInspectionSurvayer)
{
_tblInspectionSurvayerRepository.Add(objtblInspectionSurvayer);
_unitOfWork.Commit();
}
public void InsertBulktblInspectionSurvayer(IEnumerable<tblInspectionSurvayer> objtblInspectionSurvayer)
{
foreach (var item in objtblInspectionSurvayer)
{
 _tblInspectionSurvayerRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblInspectionSurvayer(tblInspectionSurvayer objtblInspectionSurvayer)
{
   _tblInspectionSurvayerRepository.Update(objtblInspectionSurvayer);
   _unitOfWork.Commit();
 }
public void DeletetblInspectionSurvayer(tblInspectionSurvayer objtblInspectionSurvayer)
{
    _tblInspectionSurvayerRepository.Delete(objtblInspectionSurvayer);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblInspectionSurvayerRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblInspectionSurvayerRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblInspectionSurvayerRepository != null)
       {
           _tblInspectionSurvayerRepository.Dispose();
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
 ~tblInspectionSurvayerService()
 {
     Dispose();
 }
}
}
