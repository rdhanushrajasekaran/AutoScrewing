using System;
using System.Collections.Generic;
using System.Text;

namespace AutoScrewing.Model
{
    public class DataModel
    {

        public DateTime dateTime;
        // Identification & Basic Info
        public string CustomerName { get; set; }      
        public string Division { get; set; }     
        public string SerialNumber { get; set; }   
        public string AssemblyNumber { get; set; }   
        public string TesterName { get; set; }         
        public string Shift { get; set; }         
        public string Result { get; set; }              

    }
}
