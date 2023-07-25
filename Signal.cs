using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using AngleSharp.Html.Parser;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using Signal.settings;
using AngleSharp;
using AngleSharp.Dom;
using System.Net;
using System.Text;

namespace Signal
{
    [TestClass]
   public class Signal
    {
        private static WindowsDriver<WindowsElement> _session;
        private static AppiumWebElement _addressString;

        private static AppiumWebElement _Main;
        private static AppiumWebElement _Analize;
        private static AppiumWebElement _TehStruct;
        private static AppiumWebElement _Integration;
        private static AppiumWebElement _Reports;
        private static AppiumWebElement _Directory;
        
        private static AppiumWebElement _FullSCreen;



        private static ProcessStartInfo psi;
       
     
      //  [ClassInitialize]
        public static void Setup()
        {
           
            StartWindowAppDriver();
            
            AppiumOptions appCapabilities = new AppiumOptions();
            appCapabilities.AddAdditionalCapability("app", CommonTestSettings.chrome);
            appCapabilities.AddAdditionalCapability("platformName", "Windows");
            appCapabilities.AddAdditionalCapability("deviceName", "WindowsPC");
           _session = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:4723"), appCapabilities);
           
           
            _session.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            
            Thread.Sleep(1000);
            
            // 1 страница
            
           
           }

        private static void StartWindowAppDriver()
        {

            psi = new ProcessStartInfo();
            psi.FileName = CommonTestSettings.WindowAppDriverID;
            Process.Start(psi);
                


        }

        private static void StopWindowAppDriver()
        {

            try
            {
                foreach (Process proc in Process.GetProcessesByName("conhost"))
                {
                    proc.Kill();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
               

        private static void WaitMainWindow()
        {
            for (int i = 0; i < 60; i++)
            {
                Thread.Sleep(TimeSpan.FromSeconds(1));
                if (_session.Title != null)
                {
                    if (_session.Title.StartsWith("Диагностика"))
                        return;
                }

              //  testContext.WriteLine(string.Format("Ждем окно дальше, попытка №{0}", i + 1));

                if (_session.WindowHandles.Count > 0) _session.SwitchTo().Window(_session.WindowHandles[0]);
            }

            throw new InvalidOperationException("Не дождались главного окна конфигуратора");
        }

       
        [ClassCleanup]
        public static void Cleanup()
        {
            // DeleteAllObjects();
            if (_session != null)
            {
               // _mainWindow.SendKeys(Keys.Alt + Keys.F4);
                // _session.Close();
                _session.Quit();
                _session = null;
            }

        }

        [TestMethod]
        public void start_chrome()
        {
            Setup();
            var codeWeb = GetCodeAsync("http://194.67.117.170/signal/integration-journal");


            _addressString = _session.FindElementByName("Адресная строка и строка поиска");
            _addressString.SendKeys("http://194.67.117.170/signal/home");
            _addressString.SendKeys(Keys.Enter);

            WaitMainWindow();
            //Thread.Sleep(3000);
            //Debug.WriteLine(_session.Title);
             
            _Main = _session.FindElementByName("Главная");
            _Analize = _session.FindElementByName("Аналитика");
            _TehStruct = _session.FindElementByName("Тех. структура");
            _Integration = _session.FindElementByName("Интеграция");
            _Reports = _session.FindElementByName("Отчеты");
            _Directory = _session.FindElementByName("Справочники");

            _Main.Click();
            Thread.Sleep(5000);
             _Analize.Click();
            Thread.Sleep(5000);
            _session.FindElementByName("Нижновэнерго").Click();
            Thread.Sleep(5000);
            _session.FindElementByName("Тулэнерго").Click();
            Thread.Sleep(5000);
            _session.FindElementByName("Янтарьэнерго").Click();
            Thread.Sleep(5000);
            _session.FindElementByName("Ярэнерго").Click();
            Thread.Sleep(5000);
            _TehStruct.Click();
            Thread.Sleep(5000);
       
            _Integration.Click();
            Thread.Sleep(5000);
            _session.FindElementByName("Параметры").Click();
            Thread.Sleep(5000);
            _session.FindElementByName("Журнал интеграции").Click();
            Thread.Sleep(5000);
            _Reports.Click();
            Thread.Sleep(5000);
            _Directory.Click();
            Thread.Sleep(5000);


        }

        public static async System.Threading.Tasks.Task<string> GetCodeAsync(string urlAddress)
        {
            WebProxy myProxy = new WebProxy("http://opo-tfs.zav.mir", 8080);
            
            var httpClientHandler = new HttpClientHandler
            {
                Proxy = myProxy,
            };

            // Disable SSL verification
            httpClientHandler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            // Finally, create the HTTP client object
            var client = new HttpClient(handler: httpClientHandler, disposeHandler: true);
            string result = "";
            try {
                result = await client.GetStringAsync(urlAddress); 
            }
            catch (Exception e) {
                Console.WriteLine(e);
            }

            Console.WriteLine(result);

            return result;
        }

        public void Unstall_All()
        {

                       
            Setup();
            WaitMainWindow();
         
        }
        private bool IsProcessOpen(string name)
        {
            foreach (Process clsProcess in Process.GetProcesses())
            {
                if (clsProcess.ProcessName.Contains(name))
                {
                    return true;
                }
            }
            return false;
        }
        private void CheckingComponentLaunch(string nameProcess)
        {
           // var processes = Process.GetProcessesByName("SeviceSynch.exe");

           try
                {
                    Process[] processes = Process.GetProcessesByName(nameProcess);
                    foreach (Process clsProcess in processes)
                    {
                        try
                        {
                            clsProcess.Kill();
                        }
                        catch (Exception e)
                        {
                            Debug.WriteLine("Не удалось убить процесс....");
                        }
                    }
                }
                catch { Debug.WriteLine("Не удалось убить процесс...."); }

            }
        public static void renameInstall()
        {
            string[] files = Directory.GetFiles("C:\\Test\\");
            string nameinstall = "";
            try
            {
                foreach (string s in files)
                {
                    if (s.StartsWith("C:\\Test\\PC_DCS_x64_")) nameinstall = s;
                }
                File.Copy(nameinstall, "C:\\Test\\PC_DCS_OPCv5.0.msi", true);
                File.Delete(nameinstall);
                Assert.IsTrue(File.Exists("C:\\Test\\PC_DCS_OPCv5.0.msi"));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка переименования файла инсталяции");
            }
        }
    }
   
   
   

}
