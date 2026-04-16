using Hotel_system.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel_system.ServiceTye_repo
{
    public class repo_service:Iservice
    {
        Appdbcontext db;
        public repo_service(Appdbcontext context)
        {
            db=context;
        }
        public List<ServiceType> returnallservice()
        {
            var services=db.ServiceTypes.Include(a=>a.User).ToList();
            return services;
        }
        public void Createservice(ServiceType serviceType)
        {
           db.ServiceTypes.Add(serviceType);
            db.SaveChanges();
        }
       
        public ServiceType GetserviceByid(int id)
        {
            var servvice = db.ServiceTypes.Find(id);
            db.ServiceTypes.Remove(servvice);
            return servvice;
        }

    }
}
