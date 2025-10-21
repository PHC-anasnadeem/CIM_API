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
public class regnofromjavedsbService : IregnofromjavedsbService
{
private readonly IregnofromjavedsbRepository _regnofromjavedsbRepository;
private readonly IUnitofWork _unitOfWork;
public regnofromjavedsbService(IregnofromjavedsbRepository objregnofromjavedsbRepository, IUnitofWork unitOfWork)
{
 _regnofromjavedsbRepository = objregnofromjavedsbRepository;
 _unitOfWork = unitOfWork;
}
#region IregnofromjavedsbService Members
public IEnumerable<regnofromjavedsb> Getregnofromjavedsbs()
{
 return _regnofromjavedsbRepository.GetAll();
}
public IQueryable<regnofromjavedsb> Getregnofromjavedsbs(Expression<Func<regnofromjavedsb, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _regnofromjavedsbRepository.GetMany(where);
}
public regnofromjavedsb GetregnofromjavedsbById(int id)
{
 return _regnofromjavedsbRepository.GetById(id);
}
public void Insertregnofromjavedsb(regnofromjavedsb objregnofromjavedsb)
{
_regnofromjavedsbRepository.Add(objregnofromjavedsb);
_unitOfWork.Commit();
}
public void InsertBulkregnofromjavedsb(IEnumerable<regnofromjavedsb> objregnofromjavedsb)
{
foreach (var item in objregnofromjavedsb)
{
 _regnofromjavedsbRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updateregnofromjavedsb(regnofromjavedsb objregnofromjavedsb)
{
   _regnofromjavedsbRepository.Update(objregnofromjavedsb);
   _unitOfWork.Commit();
 }
public void Deleteregnofromjavedsb(regnofromjavedsb objregnofromjavedsb)
{
    _regnofromjavedsbRepository.Delete(objregnofromjavedsb);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _regnofromjavedsbRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _regnofromjavedsbRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_regnofromjavedsbRepository != null)
       {
           _regnofromjavedsbRepository.Dispose();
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
 ~regnofromjavedsbService()
 {
     Dispose();
 }
}
}
