using DB_WS.db;
using DB_WS.entities;
using System.Collections.Generic;
using System.Web.Services;

namespace DB_WS.api
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class CityWS : System.Web.Services.WebService
    {
        [WebMethod]
        public List<City> getAllCities()
        {
            CityRepository cityRepository = new CityRepository();
            return cityRepository.getAllCities();
        }
    }
}