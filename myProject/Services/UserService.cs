// using System.Linq;
// using System.Collections.Generic;
// using Microsoft.AspNetCore.Mvc;
// using System.Threading.Tasks;
// using myProject.Models;
// using myProject.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using myProject.Interfaces;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;


namespace myProject.Services;

public class UserService : IUserService
{
    
    private List<User> list;
 private string filePath;
        public UserService(IWebHostEnvironment webHost)
        {
            //this.webHost = webHost;
            this.filePath = Path.Combine(webHost.ContentRootPath, "Data", "User.json");
            using (var jsonFile = File.OpenText(filePath))
            {
                var content = jsonFile.ReadToEnd();
                Users = JsonSerializer.Deserialize<List<User>>(content,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
        }

        private void saveToFile()
        {
            var text = JsonSerializer.Serialize(Users);
            File.WriteAllText(filePath, text);
        }

    public UserService()
    {
        list = new List<User>
        {
            new User { Id = 1, Name = "sari Rabinovitch", Age = 20, Gender = "female"},
            new User { Id = 2, Name = "Tamer Rotan", Age = 21, Gender = "female"},
            new User { Id = 4, Name = "Yahakov Cohen", Age = 13, Gender = "male"},
            new User { Id = 3, Name = "Beni Levi", Age = 23, Gender = "male"}
        };
    }


    public List<User> Get()
    {            saveToFile();

        return list;
    }

    public User find(int id)
    {
                    saveToFile();

        return list.FirstOrDefault(p => p.Id == id);

    }

    public User Get(int id) => find(id);


    public User Create(User newUser)
    {
        var maxId = list.Max(p => p.Id);
        newUser.Id = maxId + 1;
        list.Add(newUser);
                    saveToFile();

        return newUser;
    }


    public bool Update(int id, User newUser)
    {
        var user = find(id);
        if (user == null)
            return false;
        if (user.Id != newUser.Id)
            return false;

        var index = list.IndexOf(user);
        list[index] = newUser;
                    saveToFile();


        return true;
    }

    public bool Delete(int id)
    {
        var user = find(id);
        if (user == null)
            return false;
        list.Remove(user);
                    saveToFile();

        return true;
    }


}

    
public static class UserServiceExtension
{
    public static void addUserService(this IServiceCollection services)
    {
        services.AddSingleton<IUserService, UserService>();
    }
}