using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedesanDalianaLab7.Models
{
    public class Shop
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ShopName { get; set; }
        public string Adress { get; set; }
        [ForeignKey(typeof(Shop))]
        public int ShopID { get; set; }
        public string ShopDetails
        {
            get
            {
                return ShopName + "\n" + Adress;
            }
        }

        [OneToMany]
        public List<ShopList> ShopLists { get; set; }

    }
}
