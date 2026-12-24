using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookstore.Models;

namespace Bookstore.WrapModels
{
    public class User
    {
        private Models.User? user;
        
        public int Id { get => user?.Id??-1; }
        public string Name { get => user?.Name ?? ""; }
        public string Surname { get => user?.Surname ?? ""; }
        public string Lastname { get => user?.Lastname ?? ""; }
        public string FIO { get => user == null ? "Гость" : $"{user.Surname} {user.Name[0]}." + (user.Lastname != null? " "+user.Lastname[0]+".":""); }
        public bool IsGuest { get=>user == null; }
        public int Role { get => user?.RoleId ?? 0; }
        public bool CanFiltration { get => Role== 1 || Role == 2; }
        public bool CanViewOrders { get => Role == 1 || Role == 2; }
        public bool CanEdit {  get => Role == 1; }
        public User()
        {

            user = null;
        }
        public User(string login,string password)
        {
            user = DB.Context.Users.Where(x => x.Login == login && x.Password == password).FirstOrDefault();
            if(user == null)
            {
                throw new Exception("Неверный логин или пароль!");
            }
        }
    }
}
