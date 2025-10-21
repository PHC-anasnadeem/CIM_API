using DataAccess.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess.DAL
{
    public class UnitofWork : IUnitofWork
    {
        private readonly IDbFactory _dbFactory;
        private PWSEntities _context;

        /// <summary>
        /// 
        /// </summary>s
        /// <param name="dbFactory"></param>
        public UnitofWork(IDbFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        /// <summary>
        /// 
        /// </summary>
        protected PWSEntities Context
        {
            get { return _context ?? (_context = _dbFactory.Get()); }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Commit()
        {
            Context.SaveChanges();
           
        }
        public void Dispose()
        {
            //Dispose(true);
            //GC.SuppressFinalize(this);
            ////GC.Collect();
            ////GC.WaitForPendingFinalizers(); ;
        }
       
        public virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                //if (_context != null)
                //{
                //    _context.Dispose();
                //    _context = null;
                //}
            }
        }
        ~UnitofWork()
        {
            Dispose();
        }
    }
}
