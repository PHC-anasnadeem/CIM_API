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
public class tblComplaint_ConvictionTypeService : ItblComplaint_ConvictionTypeService
{
private readonly ItblComplaint_ConvictionTypeRepository _tblComplaint_ConvictionTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_ConvictionTypeService(ItblComplaint_ConvictionTypeRepository objtblComplaint_ConvictionTypeRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_ConvictionTypeRepository = objtblComplaint_ConvictionTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_ConvictionTypeService Members
public IEnumerable<tblComplaint_ConvictionType> GettblComplaint_ConvictionTypes()
{
 return _tblComplaint_ConvictionTypeRepository.GetAll();
}
public IQueryable<tblComplaint_ConvictionType> GettblComplaint_ConvictionTypes(Expression<Func<tblComplaint_ConvictionType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_ConvictionTypeRepository.GetMany(where);
}
public tblComplaint_ConvictionType GettblComplaint_ConvictionTypeById(int id)
{
 return _tblComplaint_ConvictionTypeRepository.GetById(id);
}
public void InserttblComplaint_ConvictionType(tblComplaint_ConvictionType objtblComplaint_ConvictionType)
{
_tblComplaint_ConvictionTypeRepository.Add(objtblComplaint_ConvictionType);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_ConvictionType(IEnumerable<tblComplaint_ConvictionType> objtblComplaint_ConvictionType)
{
foreach (var item in objtblComplaint_ConvictionType)
{
 _tblComplaint_ConvictionTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_ConvictionType(tblComplaint_ConvictionType objtblComplaint_ConvictionType)
{
   _tblComplaint_ConvictionTypeRepository.Update(objtblComplaint_ConvictionType);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_ConvictionType(tblComplaint_ConvictionType objtblComplaint_ConvictionType)
{
    _tblComplaint_ConvictionTypeRepository.Delete(objtblComplaint_ConvictionType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_ConvictionTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_ConvictionTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_ConvictionTypeRepository != null)
       {
           _tblComplaint_ConvictionTypeRepository.Dispose();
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
 ~tblComplaint_ConvictionTypeService()
 {
     Dispose();
 }
}
}
