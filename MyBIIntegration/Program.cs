using MyBIIntegration.Default;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBIIntegration
{
    public class Program
    {
        private static DefaultSoapClient soapClientGlobal;
        static void Main(string[] args)
        {
            //Console.WriteLine("Starting...");
            ////LoginAndLogout();
            //using (var soapClient = new DefaultSoapClient())
            //{
            //    string name = "cbaumgartner@unitedplastic.com";
            //    string password = "qQQQ1111";
            //    string company = "UPF Production";
            //    string branch = "UPF"; // Branch ID = "UPF" Branch Name = "United Plastic Fabricating"
            //    string locale = "EN-US";
            //    soapClient.Login(name, password, company, branch, locale);

            //    try
            //    {
            //        Customer customer = new Customer
            //        {
            //            CustomerID = new StringSearch { Value = "C1000003" },
            //        };
            //        Console.WriteLine($"CustomerID: {customer.CustomerID?.Value}");
            //        Customer customerData = (Customer)soapClient.Get(customer);
            //        int pause = 1;
            //    }
            //    finally
            //    {
            //        //Sign out from Acumatica ERP
            //        soapClient.Logout();
            //    }
            //}
            //Console.WriteLine("Done.");
            //Console.ReadLine();


            //Screen context = new Screen();
            //Default.DefaultSoap defaultObject = new Default.DefaultSoap();
            //Default.DefaultSoap.Login(name, password, company, branch, locale);
        }

        public static bool LoginAndLogout()
        {
            string name = "cbaumgartner@unitedplastic.com";
            string password = "qQQQ1111";
            string company = "UPF Production";
            string branch = "UPF"; // Branch ID = "UPF" Branch Name = "United Plastic Fabricating"
            string locale = "EN-US";
            using (var soapClient = new DefaultSoapClient())
            {
                try
                {
                    //Log in to Acumatica ERP
                    soapClient.Login(name, password, company, branch, null);
                }
                catch
                {
                    return false; // login failed
                }

                    
                try
                {
                    //Work with Acumatica ERP through the web services API
                }
                finally
                {
                    //Sign out from Acumatica ERP
                    soapClient.Logout();
                }

            }
            return true;
        }

        /// <summary>
        /// login with the given username and password. 
        /// must be called within a using (var soapClient = new DefaultSoapClient()) block
        /// </summary>
        /// <param name="username"></param>
        /// <param name="pw"></param>
        /// <returns>true if login successful, otherwise false</returns>
        private static bool Login(string username, string pw)
        {
            string name = username;
            string password = pw;
            string company = "UPF Production";
            string branch = "UPF"; // Branch ID = "UPF" Branch Name = "United Plastic Fabricating"
            string locale = "EN-US";
            try
            {
                //Log in to Acumatica ERP
                soapClientGlobal.Login(name, password, company, branch, locale);
            }
            catch
            {
                return false; // login failed
            }
            return true;
        }

        public static bool DummyFunction()
        {
            using (var soapClient = new DefaultSoapClient())
            {
                soapClientGlobal = soapClient;
                bool loginSuccess = Login("cbaumgartner@unitedplastic.com", "qQQQ1111");
                if (!loginSuccess)
                {
                    return false;
                }

                try
                {
                    //Work with Acumatica ERP through the web services API
                }
                finally
                {
                    //Sign out from Acumatica ERP
                    soapClient.Logout();
                }
                return true;
            }
        }

        public static void GetCustomerData()
        {
            using (var soapClient = new DefaultSoapClient())
            {
                soapClientGlobal = soapClient;
                bool loginSuccess = Login("cbaumgartner@unitedplastic.com", "qQQQ1111");
                if (!loginSuccess)
                {
                    return;
                }

                try
                {
                    Customer customer = new Customer
                    {
                        CustomerID = new StringSearch { Value = "C1000003" },
                    };
                    Console.WriteLine($"CustomerID: {customer.CustomerID?.Value}");
                    Customer customerData = (Customer)soapClient.Get(customer);

                }
                finally
                {
                    //Sign out from Acumatica ERP
                    soapClient.Logout();
                }
                return;
            }
        }

        public static void GetProductionOrder()
        {
            using (var soapClient = new DefaultSoapClient())
            {
                soapClientGlobal = soapClient;
                bool loginSuccess = Login("cbaumgartner@unitedplastic.com", "qQQQ1111");
                if (!loginSuccess)
                {
                    return;
                }

                try
                {
                    
                }
                finally
                {
                    //Sign out from Acumatica ERP
                    soapClient.Logout();
                }
                return;
            }
        }
    }
}
