using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private static List<City> cities = new List<City>();

        // GET: api/<ClientsController>
        [HttpGet]
        public async Task<IEnumerable<City>> Get()
        {
            return await City_Dal.GetAll();
        }


        // POST api/<ClientsController>
        [HttpPost]
        public async Task Post([FromBody] City curCity)
        {
            await City_Dal.Insert(curCity);
        }

        // PUT api/<CitysController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] City curCity)
        {
            await City_Dal.Update(id, curCity);
        }
        //DELETE api/<CitysController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await City_Dal.Delete(id);
        }
    }
}
