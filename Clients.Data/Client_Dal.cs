using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Client_Dal
    {
        const string TABLE_NAME = "Table_Client";

        public static async Task<IEnumerable<Client>> GetAll()
        {
            string sql = $@"
        SELECT 
            {TABLE_NAME}.Id, 
            {TABLE_NAME}.FirstName, 
            {TABLE_NAME}.LastName, 
            {TABLE_NAME}.BirthYear,
            {TABLE_NAME}.Email,
            {TABLE_NAME}.Password,
            {TABLE_NAME}.FullName, 
            Table_City.Id, 
            Table_City.Name
        FROM {TABLE_NAME}
        INNER JOIN Table_City ON {TABLE_NAME}.City = Table_City.Id";

            // Execute the query and retrieve the data - using the Dal class
            var clients = await _Dal.QuerySql<Client>(
            sql,
            new Type[] { typeof(Client), typeof(City) },
            objects =>
            {
                var client = (Client)objects[0];
                var city = (City)objects[1];
                client.City = city;
                return client;
            },
            splitOn: "Id"
            );
            // Return the list of clients
            return clients;
        }




        // Add a new client
        public static async Task Insert(Client curClient)
        {
            string sql = $@" INSERT INTO {TABLE_NAME} 
        (FirstName, LastName, BirthYear, Email, Password, FullName, City) 
        VALUES 
        (@FirstName, @LastName, @BirthYear, @Email, @Password, @FullName, @CityId)";

            // Convert first letter of FirstName and LastName to uppercase
            curClient.FirstName = char.ToUpper(curClient.FirstName[0]) + curClient.FirstName.Substring(1).ToLower();
            curClient.LastName = char.ToUpper(curClient.LastName[0]) + curClient.LastName.Substring(1).ToLower();
            curClient.FullName = curClient.FirstName + " " + curClient.LastName;
            int CityId = curClient.City.Id;
            await _Dal.ExecuteSql(sql, new
            {
                curClient.FirstName,
                curClient.LastName,
                curClient.BirthYear,
                curClient.Email,
                curClient.Password,
                curClient.FullName,
                CityId  // Include the City Id
            });
        }

        public static async Task Update(int id, Client curClient)
        {
            string sql = $@"UPDATE {TABLE_NAME} SET 
            FirstName = @FirstName, 
            LastName = @LastName, 
            BirthYear = @BirthYear, 
            Email = @Email, 
            Password = @Password, 
            FullName = @FullName, 
            City = @CityId
        WHERE Id = @Id";

            // Convert first letter of FirstName and LastName to uppercase
            curClient.FirstName = char.ToUpper(curClient.FirstName[0]) + curClient.FirstName.Substring(1).ToLower();
            curClient.LastName = char.ToUpper(curClient.LastName[0]) + curClient.LastName.Substring(1).ToLower();
            curClient.FullName = curClient.FirstName + " " + curClient.LastName;
            int CityId = curClient.City.Id;
            int Id = curClient.Id;
            await _Dal.ExecuteSql(sql, new
            {
                curClient.FirstName,
                curClient.LastName,
                curClient.BirthYear,
                curClient.Email,
                curClient.Password,
                curClient.FullName,
                CityId, // Include the City Id
                Id // Identify which client to update
            });
        }



        // Delete a client by ID
        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM {TABLE_NAME} WHERE Id = @Id";
            await _Dal.ExecuteSql(sql, new { Id = id });
        }


    }
}
