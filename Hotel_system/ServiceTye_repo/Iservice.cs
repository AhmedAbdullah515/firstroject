using Hotel_system.Models;

namespace Hotel_system.ServiceTye_repo
{
    public interface Iservice
    {

        public List<ServiceType> returnallservice();
        public void Createservice(ServiceType serviceType);
      
        public ServiceType GetserviceByid(int id);

    }
}
