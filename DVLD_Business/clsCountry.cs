using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;

namespace DVLD_Business
{
    internal class clsCountry
    {
        public string Name { get; set; }
        public int ID { set; get; }

        clsCountry()
        {
            this.ID = -1;
            this.Name = ""; 
        }
        clsCountry(int ID,string Name)
        {
            this.ID = ID;
            this.Name = Name;
        }
            

       public static clsCountry Find(int ID)
        {
            string CountryName = "";
            if (clsCountryData.getCountryInfoByID(ID, ref CountryName))
            {
                return new clsCountry(ID, CountryName);
            }
            else
                return null;
           
        }
        public static clsCountry Find (string CountryName)
        {
            int ID = -1;

            if (clsCountryData.getCountryInfoByName(CountryName, ref ID))
            {
                return new clsCountry(ID, CountryName);
            } else
                return null;
           
        }
         
        public static DataTable GetAllCountry()
        {
            return clsCountryData.getAllCounties();
        }
    }
}
