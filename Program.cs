using software_company.data;
using software_company.enums;
using software_company.service;
using software_company.service.impl;

namespace software_company
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();   
          
            Application.Run(new Form1());         
        }
    }
}