using Microsoft.AspNetCore.Mvc;
using Clients.Model;
using Clients.Data;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private static List<Client> clients = new List<Client>();

        // GET: api/<ClientsController>
        [HttpGet]
        public async Task<IEnumerable<Client>> Get()
        {
            return await Client_Dal.GetAll();
        }
         
       
        // POST api/<ClientsController>
        [HttpPost]
        public async Task Post([FromBody] Client curClient)
        {
            await Client_Dal.Insert(curClient);

        }

        // PUT api/<ClientsController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Client curClient)
        {
            await Client_Dal.Update(id,curClient);
        }
        //DELETE api/<ClientsController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await Client_Dal.Delete(id);

        }


        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/
        // later use =>  ? :
        [HttpPut("SetCompleted/{id}")]
        public void SetCompleted(int id, [FromBody] bool isComplete)  // שירות לפעולת עדכון, כמו כל פעולת עדכון- תהיה מסוג "פוט".שים 
        {
            foreach (Client item in clients)
            {
                if (item.Id == id) { item.updatesTIME_itemIsComplete_IF(isComplete); return; }
            }
        }


        [HttpPut("MoveUp/{id}")]
        public void MoveUp(int id)
        {
            for (int i = 0; i < clients.Count; i++)
            {
                if (i == id && i > 0)
                {
                    Client temp = clients[i];
                    clients[i] = clients[i - 1];
                    clients[i - 1] = temp;
                    return;
                }
            }
        }

        [HttpPut("MoveDown/{id}")]
        public void MoveDown(int id)
        {
            for (int i = 0; i < clients.Count - 1; i++)
            {
                if (i == id)
                {
                    Client temp = clients[i];
                    clients[i] = clients[i + 1];
                    clients[i + 1] = temp;
                    return;
                }
            }
        }

        /*@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*/
    }
}
